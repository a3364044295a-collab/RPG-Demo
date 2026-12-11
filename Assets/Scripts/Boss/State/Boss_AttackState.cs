using Unity.VisualScripting;
using UnityEngine;

public class Boss_AttackState : BossStateBase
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
            if (value >= boss.standAttackConfig.Length)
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
        boss.Model.SetRootMotionAction(OnRootMotion);
        //播放攻击动画
        StandAttack();
    }

    public override void Exit()
    {
        boss.OnSkillOver();
        boss.Model.ClearRootMotionAction();
    }

    private void StandAttack()
    {
        //boss进入攻击时朝向角色
        boss.transform.LookAt(boss.targetPlayer.transform);
        //实现连续普攻
        boss.StartAttack(boss.standAttackConfig[currentAttackIndex]);
    }

    public override void Update()
    {
        if (!HasAttackConfig())
        {
            boss.ChangeState(BossState.Idle);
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
    }

    private bool HasAttackConfig()
    {
        return boss.standAttackConfig != null && boss.standAttackConfig.Length > 0;
    }

    private void CacheAttackInput()
    {
        if (attackInputBuffer && Time.unscaledTime > attackInputExpireTime)
        {
            attackInputBuffer = false;
        }

        float distance = Vector3.Distance(boss.transform.position, boss.targetPlayer.transform.position);

        if (distance <= boss.standAttackRange && boss.CanSwitchSkill)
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
        if (!CheckAnimationName(boss.standAttackConfig[currentAttackIndex].AnimationName, out float animationTime)) return false;
        if (animationTime <= 0.9f) return false;

        boss.ChangeState(BossState.Idle);
        return true;
    }

    private bool CheckStandAttack()
    {
        return attackInputBuffer
            && Time.unscaledTime <= attackInputExpireTime
            && boss.CanSwitchSkill;
    }

    private void OnRootMotion(Vector3 deltaPostion, Quaternion deltaRotation)
    {
        deltaPostion.y = boss.gravity * Time.deltaTime;
        boss.CharacterController.Move(deltaPostion);
    }
}
