using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public abstract class ModelBase : MonoBehaviour
{
    [SerializeField] protected Animator animator;
    public Animator Animator { get { return animator; } }
    protected ISkillOwner skillOwner;
    [SerializeField] Weapon_Controller[] weapons;

    public void Init(ISkillOwner skillOwner, List<string> enemyTagList)
    {
        //this.footStepAction = footStepAction;
        this.skillOwner = skillOwner;
        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].Init(enemyTagList, skillOwner.OnHit);
        }
    }

    #region 根运动
    protected Action<Vector3, Quaternion> rootMotionAction;

    public void SetRootMotionAction(Action<Vector3, Quaternion> rootMotionAction)
    {
        this.rootMotionAction = rootMotionAction;
    }

    public void ClearRootMotionAction()
    {
        rootMotionAction = null;
    }

    protected void OnAnimatorMove()
    {
        rootMotionAction?.Invoke(animator.deltaPosition, animator.deltaRotation);
    }
    #endregion

    #region 动画事件
    protected void FootStep()
    {
        skillOwner.OnFootStep();
    }

    protected void StartSkillHit(int attackDataIndex)
    {
        skillOwner.StartSkillHit(attackDataIndex);//实现音效特效等

        //SkillAttackData attackData = skillOwner.GetAttackData(attackDataIndex);//获取该段攻击的配置

        //foreach (int weaponIndex in attackData.WeaponIndexes)
        //{
        //    weapons[weaponIndex].StartSkillHit();
        //}
    }

    protected void StopSkillHit(int attackDataIndex)
    {
        skillOwner.StopSkillHit(attackDataIndex);

        //SkillAttackData attackData = skillOwner.GetAttackData(attackDataIndex);

        //foreach (int weaponIndex in attackData.WeaponIndexes)
        //{
        //    weapons[weaponIndex].StopSkillHit();
        //}
    }

    protected void SkillCanSwitch()
    {
        skillOwner.SkillCanSwitch();
    }

    #endregion
}
