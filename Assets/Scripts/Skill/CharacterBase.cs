using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterBase : MonoBehaviour, IStateMachineOwner, ISkillOwner, IHurt
{
    [SerializeField] protected ModelBase model;//模型脚本
    public ModelBase Model { get => model; }//模型脚本的属性
    public Transform ModelTransform => Model.transform;

    [SerializeField] protected CharacterController charactercontroller;//控制器组件
    public CharacterController CharacterController { get => charactercontroller; }//控制器的属性

    [SerializeField] protected AudioSource audioSource;
    protected StateMachine stateMachine;//状态机脚本

    public AudioClip[] footStepAudioClips;
    public List<string> enemyTagList;
    protected string _currentAnimName; // 记录当前播放的动画名称
    public SkillConfig[] standAttackConfig;

    public float gravity = -9.8f;//重力


    public virtual void Init()
    {
        Model.Init(this, enemyTagList);//初始化脚步声事件

        stateMachine = new StateMachine();//实例化状态机脚本
        stateMachine.Init(this);//状态机脚本初始化
        CanSwitchSkill = true;
    }

    #region 技能相关
    public Skill_HitData hitData { get; protected set; }
    public ISkillOwner hurtSource { get; protected set; }

    public SkillConfig CurrentSkillconfig { get; private set; }
    protected int currentHitIndex = 0;
    public bool CanSwitchSkill { get; private set; }

    Transform ISkillOwner.ModelTransform => ModelTransform;

    protected List<IHurt> currentHitEnemies = new List<IHurt>();

    public void StartAttack(SkillConfig skillConfig)
    {
        CanSwitchSkill = false;//防止立即切换技能
        CurrentSkillconfig = skillConfig;
        currentHitIndex = 0;
        //播放动画
        PlayerAnimation(CurrentSkillconfig.AnimationName);
        //技能释放音效
        PlayerAudio(CurrentSkillconfig.ReleaseData.AudioClip);
        //技能释放物体
        SpawnSkillObject(skillConfig.ReleaseData.SpawnObj);
    }

    public void StartSkillHit(int attackDataIndex)
    {
        if (CurrentSkillconfig == null || CurrentSkillconfig.AttackData == null || CurrentSkillconfig.AttackData.Length == 0) return;

        if (attackDataIndex < 0 || attackDataIndex >= CurrentSkillconfig.AttackData.Length)
        {
            Debug.LogWarning($"StartSkillHit 传入的索引 {attackDataIndex} 超出 AttackData 范围，已使用 0 号配置。", this);
            attackDataIndex = 0;
        }

        currentHitIndex = attackDataIndex;
        currentHitEnemies.Clear();

        SkillAttackData attackData = CurrentSkillconfig.AttackData[attackDataIndex];
        //攻击释放音效
        PlayerAudio(attackData.AudioClip);
        //攻击释放物体
        SpawnSkillObjects(attackData.SpawnObj);
        CheckFanHit(attackData);
    }

    protected void CheckFanHit(SkillAttackData attackData)
    {
        Vector3 center = Model.transform.TransformPoint(attackData.AttackOffset);

        Collider[] colliders = Physics.OverlapSphere(center, attackData.AttackRadius);

        foreach (Collider other in colliders)
        {
            if (!enemyTagList.Contains(other.tag)) continue;

            IHurt enemy = other.GetComponentInParent<IHurt>();
            if (enemy == null) continue;

            Vector3 dir = other.transform.position - center;
            dir.y = 0;

            if (dir.sqrMagnitude <= 0.001f) continue;

            float angle = Vector3.Angle(Model.transform.forward, dir.normalized);

            if (angle <= attackData.AttackAngle * 0.5f)
            {
                if (currentHitEnemies.Contains(enemy)) continue;

                currentHitEnemies.Add(enemy);
                Vector3 hitPoint = other.ClosestPoint(center);
                OnHit(enemy, hitPoint);
            }
        }
    }

   

    /// <summary>
    /// 生成单个物体
    /// </summary>
    /// <param name="spawnObj"></param>
    public void SpawnSkillObject(Skill_SpawnObj spawnObj)
    {
        if (spawnObj != null && spawnObj.Prefab != null)
        {
            StartCoroutine(DoSpawnObject(spawnObj));
        }
    }

    /// <summary>
    /// 生成所有物体
    /// </summary>
    /// <param name="spawnObjs"></param>
    public void SpawnSkillObjects(Skill_SpawnObj[] spawnObjs)
    {
        if (spawnObjs == null) return;

        foreach (Skill_SpawnObj spawnObj in spawnObjs)
        {
            SpawnSkillObject(spawnObj);
        }
    }

    protected IEnumerator DoSpawnObject(Skill_SpawnObj spawnObj)
    {
        //延迟时间
        yield return new WaitForSeconds(spawnObj.Time);

        Transform spawnRoot = GetSpawnRoot(spawnObj);
        GameObject skillObj = GameObject.Instantiate(spawnObj.Prefab, Model.transform);
        //一般特效的生成是相对于主角或挂点的
        skillObj.transform.position = spawnRoot.TransformPoint(spawnObj.Position);
        skillObj.transform.rotation = spawnRoot.rotation * Quaternion.Euler(spawnObj.Rotation);
        skillObj.transform.localScale = GetSpawnScale(spawnObj);
        SkipParticleTime(skillObj, spawnObj.SkipTime);
        PlayerAudio(spawnObj.AudioClip);
    }

    protected Transform GetSpawnRoot(Skill_SpawnObj spawnObj)
    {
        if (spawnObj == null || string.IsNullOrEmpty(spawnObj.AttachPointName))
        {
            return Model.transform;
        }

        Transform attachPoint = FindChildByName(Model.transform, spawnObj.AttachPointName);
        return attachPoint != null ? attachPoint : Model.transform;
    }

    protected Transform FindChildByName(Transform root, string childName)
    {
        if (root.name == childName) return root;

        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindChildByName(root.GetChild(i), childName);
            if (found != null) return found;
        }

        return null;
    }

    /// <summary>
    /// 如果缩放为0就默认变为1
    /// </summary>
    /// <param name="spawnObj"></param>
    /// <returns></returns>
    protected Vector3 GetSpawnScale(Skill_SpawnObj spawnObj)
    {
        return spawnObj.Scale == Vector3.zero ? Vector3.one : spawnObj.Scale;
    }

    protected void SkipParticleTime(GameObject effectObj, float skipTime)
    {
        if (skipTime <= 0) return;

        ParticleSystem[] particleSystems = effectObj.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem particleSystem in particleSystems)
        {
            particleSystem.Simulate(skipTime, true, true);
            particleSystem.Play(true);
        }
    }

    public virtual void OnHit(IHurt target, Vector3 hitPositoin)
    {
       
    }

    public void StopSkillHit(int weaponIndex)
    {

    }

    public void SkillCanSwitch()
    {
        CanSwitchSkill = true;
    }

    protected IEnumerator HitStop(float time, float timeScale)
    {
        Time.timeScale = timeScale;
        yield return new WaitForSecondsRealtime(time);//这里要用真实时间，不然会受到时间缩放的影响
        Time.timeScale = 1f;
    }

    protected IEnumerator DoSkillHitSpawnObj(Skill_SpawnObj spawnObj, Vector3 spawnPoint)
    {
        if (spawnObj == null || spawnObj.Prefab == null) yield break;

        yield return new WaitForSeconds(spawnObj.Time);

        GameObject go = Instantiate(spawnObj.Prefab);
        go.transform.position = spawnPoint + spawnObj.Position;
        go.transform.LookAt(Camera.main.transform);
        go.transform.eulerAngles += spawnObj.Rotation;
        go.transform.localScale = GetSpawnScale(spawnObj);

        SkipParticleTime(go, spawnObj.SkipTime);
        PlayerAudio(spawnObj.AudioClip);
    }

    public void OnSkillOver()
    {
        CanSwitchSkill = true;
    }
    #endregion
    protected void StartFreezeFrame(float time, float timeScale)
    {
        if (time > 0)
            StartCoroutine(HitStop(time, timeScale));
    }

    protected IEnumerator DoSkillHitEF(SkillHitEFConfig hitEFConfig, Vector3 spawnPoint)
    {
        if (hitEFConfig == null) yield break;

        PlayerAudio(hitEFConfig.AudioClip);
        if (hitEFConfig.SpawnObj == null) yield break;

        foreach (Skill_SpawnObj spawnObj in hitEFConfig.SpawnObj)
        {
            StartCoroutine(DoSkillHitSpawnObj(spawnObj, spawnPoint));
        }
    }

    /// <summary>
    /// 有过渡的进入下一个动画
    /// </summary>
    /// <param name="animationName"></param>
    /// <param name="fixTransitionDuration"></param>
    public void PlayerAnimation(string animationName, float fixTransitionDuration = 0.25f)
    {
        // 如果要播放的动画和当前正在播放的一样，直接返回，避免重复调用
        if (animationName == _currentAnimName) return;

        Model.Animator.CrossFadeInFixedTime(animationName, fixTransitionDuration);
        _currentAnimName = animationName;
    }

    public void OnFootStep()
    {
        audioSource.PlayOneShot(footStepAudioClips[Random.Range(0, footStepAudioClips.Length)]);
    }

    public void PlayerAudio(AudioClip audioClip)
    {
        if (audioClip != null)
        {
            audioSource.PlayOneShot(audioClip);
        }
    }

    public SkillAttackData GetAttackData(int attackDataIndex)
    {
        return CurrentSkillconfig.AttackData[attackDataIndex];
    }

    public virtual void Hurt(Skill_HitData hitData, ISkillOwner hurtSource)
    {
        this.hitData = hitData;
        this.hurtSource = hurtSource;
    }
}
