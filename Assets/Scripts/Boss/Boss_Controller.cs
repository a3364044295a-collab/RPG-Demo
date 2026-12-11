using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Boss_Controller : CharacterBase
{
    public Player_Controller targetPlayer;
    public NavMeshAgent navMeshAgent;
    public float walkRange = 5;
    public float walkSpeed;
    public float runSpeed;
    public float standAttackRange;

    private void Start()
    {
        Init();
        ChangeState(BossState.Idle);
    }

    public void ChangeState(BossState bossState, bool reCurrstate = false)
    {
        switch (bossState)
        {
            case BossState.Idle:
                stateMachine.ChangeState<Boss_IdleState>(reCurrstate);
                break;
            case BossState.Walk:
                stateMachine.ChangeState<Boss_WalkState>(reCurrstate);
                break;
            case BossState.Run:
                stateMachine.ChangeState<Boss_RunState>(reCurrstate);
                break;
            case BossState.Hurt:
                stateMachine.ChangeState<Boss_HurtState>(reCurrstate);
                break;
            case BossState.Attack:
                stateMachine.ChangeState<Boss_AttackState>(reCurrstate);
                break;
        }
    }

    public override void Hurt(Skill_HitData hitData, ISkillOwner hurtSource)
    {
        base.Hurt(hitData, hurtSource);
        ChangeState(BossState.Hurt, true);
    }

    public override void OnHit(IHurt target, Vector3 hitPositoin)
    {
        SkillAttackData attackData = CurrentSkillconfig.AttackData[currentHitIndex];
        StartCoroutine(DoSkillHitEF(attackData.SkillHitEFConfig, hitPositoin));
        StartFreezeFrame(attackData.FreezeFrameTime, attackData.ScaleTime);
        target.Hurt(attackData.HitData, this);
    }


    public void PlayerAnimation(string animationName, float fixTransitionDuration = 0.25f, bool forceReplay = false)
    {
        // 如果要播放的动画和当前正在播放的一样，直接返回，避免重复调用
        if (!forceReplay && animationName == _currentAnimName) return;

        Model.Animator.CrossFadeInFixedTime(animationName, fixTransitionDuration, 0, 0f);
        _currentAnimName = animationName;
    }
    #region UnityEditor
#if UNITY_EDITOR
    [ContextMenu("SetHurtCollider")]
    private void SetHurtCollider()
    {
        //设置所有的碰撞体为HurtCollider
        Collider[] colliders = GetComponentsInChildren<Collider>();
        for (int i = 0; i < colliders.Length; i++)
        {
            //排除武器
            if (colliders[i].GetComponent<Weapon_Controller>() == null)
            {
                colliders[i].gameObject.layer = LayerMask.NameToLayer("HurtCollider");
            }
        }

        //标记场景修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }


#endif
    #endregion

}
