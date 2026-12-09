using UnityEngine;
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
        if (target != null) base.Update();
    }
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
        nowSpeed = Mathf.MoveTowards(nowSpeed, targetSpeed, acceleration * Time.deltaTime);
        if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = dir * nowSpeed;
        velocity.y = verticalVelocity;
        cc.Move(velocity * Time.deltaTime);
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
        await BattleFlow.ShowResultAsync(false, levelData.levelName);
    }
}
