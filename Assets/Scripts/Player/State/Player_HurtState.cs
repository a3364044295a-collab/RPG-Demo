using System.Collections;
using TMPro;
using UnityEngine;

public class Player_HurtState : PlayerStateBase
{
    private Skill_HitData hitData => player.hitData;
    private ISkillOwner source => player.hurtSource;

    private Coroutine repelCoroutine;

    enum HurtChildState
    {
        //普通受伤
        NormalHurt,
        //击倒-Down
        Down,
        //击倒-Rise
        Rise
    }

    private HurtChildState hurtState;
    private HurtChildState HurtState
    {
        get => hurtState;
        set
        {
            hurtState = value;
            switch (hurtState)
            {
                case HurtChildState.NormalHurt:
                    player.OnFootStep();
                    player.PlayerAnimation("Hurt");
                    break;
                case HurtChildState.Down:
                    Vector3 targetPosition = source.ModelTransform.position;

                    // 强制目标点与 Boss 处于相同高度
                    targetPosition.y = player.ModelTransform.position.y;
                    player.ModelTransform.LookAt(targetPosition);
                    player.PlayerAnimation("Down");
                    break;
                case HurtChildState.Rise:
                    player.OnFootStep();
                    player.PlayerAnimation("Rise");
                    break;
            }
        }
    }

    public override void Enter()
    {
        currHardTime = 0;

        HurtState = hitData.Dowm ? HurtChildState.Down : HurtChildState.NormalHurt;

        //硬直
        //击退
        if (hitData.RepelVelocity != Vector3.zero)
        {
            repelCoroutine = MonoManager.Instance.StartCoroutine(DoRepel(hitData.RepelTime, hitData.RepelVelocity));
        }
    }

    private float currHardTime = 0;

    public override void Update()
    {
        //if (repelCoroutine == null)
        //{
            player.CharacterController.Move(new Vector3(0, player.gravity * Time.deltaTime, 0));
        //}
        currHardTime += Time.deltaTime;

        switch (HurtState)
        {
            case HurtChildState.NormalHurt:
                //硬直检测
                if (currHardTime >= hitData.HardTime && repelCoroutine == null)//硬直时间到了，击飞效果结束了
                {
                    player.ChangeState(PlayerState.Idle);
                }
                break;
            case HurtChildState.Down:
                if (currHardTime >= hitData.HardTime && repelCoroutine == null)//硬直时间到了，击飞效果结束了
                {
                    HurtState = HurtChildState.Rise;
                    player.OnFootStep();
                }
                break;
            case HurtChildState.Rise:
                //硬直检测
                if (CheckAnimationName("Rise", out float time) && time >= 0.99f)
                {
                    player.ChangeState(PlayerState.Idle);
                }
                break;
        }

    }

    /// <summary>
    /// 击退协程
    /// </summary>
    /// <returns></returns>
    private IEnumerator DoRepel(float time, Vector3 velocity)
    {
        float currTime = 0;
        //避免分母为0
        time = time == 0 ? 0.01f : time;
        //将位移方向修改为针对对手的方向
        Vector3 veloFromSource = source.ModelTransform.TransformDirection(velocity);

        while (currTime < time)
        {
            player.CharacterController.Move(veloFromSource / time * Time.deltaTime);
            currTime += Time.deltaTime;
            yield return null;
        }
        repelCoroutine = null;
    }

    public override void Exit()
    {
        if (repelCoroutine != null)
        {
            MonoManager.Instance.StopCoroutine(repelCoroutine);
            repelCoroutine = null;
        }
    }
}