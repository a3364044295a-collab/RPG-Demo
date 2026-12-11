using UnityEngine;

public class Player_AttackState : PlayerStateBase
{
    //当前普攻为第几段
    private int currentAttackIndex;
    private bool attackInputBuffer;
    private float attackInputExpireTime;

    // 攻击预输入只保留较短时间，避免很早的点击在之后误触发连击
    private const float AttackInputBufferDuration = 0.25f;

    public int CurrentAttackIndex
    {
        get => currentAttackIndex;
        set
        {
            if (value >= player.standAttackConfig.Length)
            {
                currentAttackIndex = 0;
            }
            else
                currentAttackIndex = value;
        }
    }

    public override void Enter()
    {
        currentAttackIndex = 0;
        attackInputBuffer = false;
        attackInputExpireTime = 0f;
        //注册根运动
        player.Model.SetRootMotionAction(OnRootMotion);
        //播放攻击动画
        StandAttack();
    }

    public override void Exit()
    {
        player.OnSkillOver();
        player.Model.ClearRootMotionAction();
    }

    private void StandAttack()
    {
        //实现连续普攻
        player.StartAttack(player.standAttackConfig[currentAttackIndex]);
    }

    public override void Update()
    {
        if (!HasAttackConfig())
        {
            player.ChangeState(PlayerState.Idle);
            return;
        }

        CacheAttackInput();

        if (TrySwitchNextAttack())
        {
            return;
        }

        if (TryReturnToIdle())
        {
            return;
        }

        HandleAttackRotation();
        TryCancelToOtherState();
    }

    private bool HasAttackConfig()
    {
        return player.standAttackConfig != null && player.standAttackConfig.Length > 0;
    }

    private void CacheAttackInput()
    {
        if (attackInputBuffer && Time.unscaledTime > attackInputExpireTime)
        {
            attackInputBuffer = false;
        }

        if (Input.GetMouseButtonDown(0))
        {
            attackInputBuffer = true;
            attackInputExpireTime = Time.unscaledTime + AttackInputBufferDuration;
        }
    }

    private bool TrySwitchNextAttack()
    {
        if (!CheckStandAttack()) return false;

        attackInputBuffer = false;
        attackInputExpireTime = 0f;
        CurrentAttackIndex = currentAttackIndex + 1;
        StandAttack();
        return true;
    }

    private bool TryReturnToIdle()
    {
        if (!CheckAnimationName(player.standAttackConfig[currentAttackIndex].AnimationName, out float animationTime)) return false;
        if (animationTime <= 0.9f) return false;

        player.ChangeState(PlayerState.Idle);
        return true;
    }

    private void HandleAttackRotation()
    {
        //旋转逻辑
        if (player.CurrentSkillconfig.ReleaseData.CanRotate)
        {
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            if (h != 0 || v != 0)
            {
                //处理旋转的控制
                Vector3 input = new Vector3(h, 0, v);
                //获取相机的旋转值y
                float y = Camera.main.transform.rotation.eulerAngles.y;
                // 让四元数与向量相乘，表示这个向量按照四元数所表达的角度进行旋转后得到新的向量
                Vector3 targetDir = Quaternion.Euler(0, y, 0) * input;
                player.Model.transform.rotation = Quaternion.Slerp(player.Model.transform.rotation, Quaternion.LookRotation(targetDir), Time.deltaTime * player.roteteSpeedForAttack);
            }
        }
    }

    private void TryCancelToOtherState()
    {
        //如果在可以取消后摇的范围内
        if (player.CanSwitchSkill)
        {
            //检测跳跃
            if (Input.GetKeyDown(KeyCode.Space))
            {
                //切换到移动状态
                MoveStatePower = 0;
                player.ChangeState(PlayerState.Jump);
                return;
            }

            //检测翻滚
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetMouseButtonDown(1))
            {
                MoveStatePower = 0;
                player.ChangeState(PlayerState.Roll);
                return;
            }

            // 移动取消
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            if (horizontal != 0f || vertical != 0f)
            {
                player.ChangeState(PlayerState.Move);
                return;
            }
        }
    }

    private bool CheckStandAttack()
    {
        return attackInputBuffer
            && Time.unscaledTime <= attackInputExpireTime
            && player.CanSwitchSkill;
    }

    private void OnRootMotion(Vector3 deltaPostion, Quaternion deltaRotation)
    {
        deltaPostion.y = player.gravity * Time.deltaTime;
        player.CharacterController.Move(deltaPostion);
    }
}
