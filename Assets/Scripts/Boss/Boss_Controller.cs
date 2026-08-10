using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Controller : MonoBehaviour, IHurt, IStateMachineOwner, ISkillOwner
{
    [SerializeField] private Boss_Model boss_Model;//模型脚本
    public Boss_Model Model { get => boss_Model; }//模型脚本的属性

    public Transform ModelTransform => Model.transform;

    private string _currentAnimName; // 记录当前播放的动画名称

    private StateMachine stateMachine;
    public List<string> enemyTagList;
    public CharacterController characterController;

    private void Start()
    {
        boss_Model.Init(this, enemyTagList);
        stateMachine = new StateMachine();
        stateMachine.Init(this);
        ChangeState(BossState.Idle);
    }

    public void ChangeState(BossState bossState, bool reCurrstate = false)
    {
        switch (bossState)
        {
            case BossState.Idle:
                stateMachine.ChangeState<Boss_IdleState>(reCurrstate);
                break;
            case BossState.Hurt:
                stateMachine.ChangeState<Boss_HurtState>(reCurrstate);
                break;
            default:
                break;
        }
    }
    public Skill_HitData hitData { get; private set; }
    public ISkillOwner hurtSource { get; private set; }
    public void Hurt(Skill_HitData hitData, ISkillOwner hurtSource)
    {
        this.hitData = hitData;
        this.hurtSource = hurtSource;
        ChangeState(BossState.Hurt, true);
    }

    public void PlayerAnimation(string animationName, float fixTransitionDuration = 0.25f, bool forceReplay = false)
    {
        // 如果要播放的动画和当前正在播放的一样，直接返回，避免重复调用
        if (!forceReplay && animationName == _currentAnimName) return;

        boss_Model.Animator.CrossFadeInFixedTime(animationName, fixTransitionDuration, 0, 0f);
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

    public void StartSkillHit(int weaponIndex)
    {
        throw new System.NotImplementedException();
    }

    public void StopSkillHit(int weaponIndex)
    {
        throw new System.NotImplementedException();
    }

    public void SkillCanSwitch()
    {
        throw new System.NotImplementedException();
    }

    public void OnHit(IHurt target, Vector3 hitPositoin)
    {
        throw new System.NotImplementedException();
    }

    public void OnFootStep()
    {
        throw new System.NotImplementedException();
    }

    public SkillAttackData GetAttackData(int attackDataIndex)
    {
        throw new System.NotImplementedException();
    }
}
