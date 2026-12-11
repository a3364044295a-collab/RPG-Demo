using Cinemachine;
using UnityEngine;

public class Player_Controller : CharacterBase
{
    [SerializeField] private CinemachineImpulseSource impulseSource;//振动源

    #region 配置类的信息
    [Header("配置")]
    public float roteteSpeed = 5;//角色旋转速度
    public float roteteSpeedForAttack = 10;//角色攻击时旋转速度
    public float walk2RunTransition = 2;//走跑切换速度
    public bool isRunMode = false;//是否处于奔跑模式
    public float walkSpeed = 1;//走路动画播放速度
    public float runSpeed = 1;//跑步动画播放速度
    public float jumpPower = 1;//跳跃力度
    public float moveSpeedForJump = 1;//跳跃时移动的速度
    public float moveSpeedForAirDown = 1;//跳跃时下降时移动的速度
    [Header("急停")]
    public string leftRunStopAnimation = "RunStop_L";//左脚急停动画状态名
    public string rightRunStopAnimation = "RunStop_R";//右脚急停动画状态名
    private bool useRightRunStop;

    #endregion

    private void Start()
    {
        //锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        Init();
        ChangeState(PlayerState.Idle);//初始切换为待机状态
    }

    public float TestValue;
    private void Update()
    {

    }

    /// <summary>
    /// 切换状态的方法
    /// </summary>
    /// <param name="playerState"></param>
    public void ChangeState(PlayerState playerState, bool reCurrstate = false)
    {
        switch (playerState)
        {
            case PlayerState.Idle:
                stateMachine.ChangeState<Player_IdleState>(reCurrstate);
                break;
            case PlayerState.Move:
                stateMachine.ChangeState<Player_MoveState>(reCurrstate);
                break;
            case PlayerState.Jump:
                stateMachine.ChangeState<Player_JumpState>(reCurrstate);
                break;
            case PlayerState.AirDown:
                stateMachine.ChangeState<Player_AirDownState>(reCurrstate);
                break;
            case PlayerState.Roll:
                stateMachine.ChangeState<Player_RollState>(reCurrstate);
                break; 
            case PlayerState.Hurt:
                stateMachine.ChangeState<Player_HurtState>(reCurrstate);
                break;
            case PlayerState.Sprint:
                stateMachine.ChangeState<Player_SprintState>(reCurrstate);
                break;
            case PlayerState.Attack:
                stateMachine.ChangeState<Player_AttackState>(reCurrstate);
                break;
        }
    }

    public void ScreenImpulse(float value)
    {
        impulseSource.GenerateImpulse(value * 2);
    }

    /// <summary>
    /// 播放左右脚交替的急停动画。
    /// </summary>
    /// <param name="fixTransitionDuration">切入急停动画的过渡时间。</param>
    public void PlayNextRunStopAnimation(float fixTransitionDuration = 0.1f)
    {
        string animationName = useRightRunStop ? rightRunStopAnimation : leftRunStopAnimation;
        useRightRunStop = !useRightRunStop;

        PlayerAnimation(animationName, fixTransitionDuration);
    }

    public override void OnHit(IHurt target, Vector3 hitPositoin)
    {
        //拿到该段攻击的数据
        SkillAttackData attackData = CurrentSkillconfig.AttackData[currentHitIndex];
        //生成基于命中配置的效果
        StartCoroutine(DoSkillHitEF(attackData.SkillHitEFConfig, hitPositoin));
        
        StartFreezeFrame(attackData.FreezeFrameTime, attackData.ScaleTime);
        //传递伤害数据
        //Todo:传递更多伤害信息
        target.Hurt(attackData.HitData, this);
    }

    public override void Hurt(Skill_HitData hitData, ISkillOwner hurtSource)
    {
        base.Hurt(hitData, hurtSource);
        ChangeState(PlayerState.Hurt, true);
    }
}
