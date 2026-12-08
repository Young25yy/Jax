using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Boss 角色 Volibear：生命周期、AI 决策、移动、普攻、受伤与胜负结算。
/// 技能触发与伤害回调拆在 Volibear.Skills.cs（partial class）。
/// </summary>
public partial class Volibear : Enemy
{
    public float distance;
    public float attackDistance = 3f;

    void OnEnable()
    {
        EventCenter.Instance.AddListener(EventType.PlayerDead, EnemyWin);
    }
    void OnDisable()
    {
        EventCenter.Instance.RemoveListener(EventType.PlayerDead, EnemyWin);
    }
    protected override void Start()
    {
        base.Start();
        EventCenter.Instance.TriggerEvent<float>(EventType.EnemyHPChange, nowHP / data.maxHP);
    }
    protected override void Update()
    {
        // 没锁定目标时不行动（等 TargetTrigger 把玩家交给它）
        if (target != null) base.Update();
    }

    /// <summary>
    /// AI 决策：按血量比例与距离决定放哪个技能（T 最优先，其次 R / E / Q）。
    /// </summary>
    protected override void CastSkills()
    {
        base.CastSkills();
        if (canCast == false) return;

        float hpPercent = nowHP / data.maxHP;
        if (nowTCD >= data.TCD && hpPercent < 0.25f) CastT();
        else if (nowRCD >= data.RCD && hpPercent < 0.55f && distance >= attackDistance) CastR();
        else if (nowECD >= data.ECD && hpPercent < 0.8f && distance <= attackDistance) CastE();
        else if (nowQCD >= data.QCD && distance <= attackDistance) CastQ();
    }

    protected override void Move()
    {
        base.Move();
        if (target == null) return;

        Vector3 dir = target.position - transform.position;
        dir.y = 0;
        distance = dir.magnitude;
        if (canMove == false) return;

        // 与玩家重合时 dir 为零向量，LookRotation 会报警告
        if (dir.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                rotateSpeed * Time.deltaTime);
        }

        float targetSpeed = 0;
        if (distance > attackDistance)
        {
            dir.Normalize();
            targetSpeed = maxSpeed;
        }

        // 逐渐加速/减速
        nowSpeed = Mathf.MoveTowards(nowSpeed, targetSpeed, acceleration * Time.deltaTime);

        // 重力
        if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = dir * nowSpeed;
        velocity.y = verticalVelocity;
        cc.Move(velocity * Time.deltaTime);

        // 归一化速度给混合树
        animator.SetFloat("speed", nowSpeed / data.speed);
    }

    protected override void Attack()
    {
        nowAttackCD += Time.deltaTime * nowAttackSpeed;
        if (nowAttackCD >= data.attackCD) nowAttackCD = data.attackCD;

        if (canAttack && distance <= attackDistance && nowAttackCD >= data.attackCD)
        {
            animator.SetTrigger("attack");
            nowAttackCD = 0;
            animator.SetInteger("attackType", attackCount % attackTypeCount);
            attackCount++;
            animator.SetFloat("attackSpeed", nowAttackSpeed);
        }
    }

    public override void Hurt(float damage)
    {
        base.Hurt(damage);
        EventCenter.Instance.TriggerEvent<float>(EventType.EnemyHPChange, nowHP / data.maxHP);
    }

    protected override void Dead()
    {
        base.Dead();
        EventCenter.Instance.TriggerEvent(EventType.EnemyDead);
    }

    public async void DeathSound()
    {
        await AudioManager.Instance.PlaySound("Volibear_Death");
    }

    public async void WinSound()
    {
        await AudioManager.Instance.PlaySound("Volibear_Win");
    }

    async void EnemyWin()
    {
        isWin = true;
        animator.SetBool("isWin", true);

        var levelData = GameDataManager.Instance.nowLevelData;
        // 结算流程（动作播完 → 冻结 → 弹面板）统一交给 BattleFlow
        await BattleFlow.ShowResultAsync(false, levelData.levelName);
    }
}
