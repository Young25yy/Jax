using UnityEngine;
public partial class Jax : Character
{
    protected Transform viewCameraTrans;
    protected bool isCounter;
    protected float counterDamage;
    void OnEnable()
    {
        EventCenter.Instance.AddListener(EventType.EnemyDead, PlayerWin);
    }
    void OnDisable()
    {
        EventCenter.Instance.RemoveListener(EventType.EnemyDead, PlayerWin);
    }
    protected override void Start()
    {
        base.Start();
        if (Camera.main != null)
            viewCameraTrans = Camera.main.transform;
        else
            Debug.LogError("[Jax] 场景缺少 MainCamera，移动方向将以世界坐标计算");
        EventCenter.Instance.TriggerEvent<float>(EventType.PlayerHPChange, nowHP / data.maxHP);
    }
    protected override void Move()
    {
        base.Move();
        if (canMove == false || viewCameraTrans == null) return;
        Vector3 camForward = viewCameraTrans.forward;
        camForward.y = 0f;
        camForward.Normalize();
        Vector3 camRight = viewCameraTrans.right;
        camRight.y = 0f;
        camRight.Normalize();
        Vector3 dir = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) dir += camForward;
        if (Input.GetKey(KeyCode.S)) dir -= camForward;
        if (Input.GetKey(KeyCode.A)) dir -= camRight;
        if (Input.GetKey(KeyCode.D)) dir += camRight;
        float targetSpeed = 0;
        if (dir.sqrMagnitude > 0.001f)
        {
            dir.Normalize();
            targetSpeed = maxSpeed;
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                rotateSpeed * Time.deltaTime);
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
        base.Attack();
        nowAttackCD += Time.deltaTime * nowAttackSpeed;
        if (canAttack && Input.GetMouseButton(0) && nowAttackCD >= data.attackCD)
        {
            animator.SetTrigger("attack");
            nowAttackCD = 0;
            animator.SetInteger("attackType", attackCount % attackTypeCount);
            attackCount++;
            animator.SetFloat("attackSpeed", nowAttackSpeed);
        }
    }
    protected override void CastSkills()
    {
        base.CastSkills();
        if (canCast && Input.GetKeyDown(KeyCode.Q) && nowQCD >= data.QCD) CastQ();
        else if (canCast && Input.GetKeyDown(KeyCode.E) && nowECD >= data.ECD) CastE();
        else if (canCast && Input.GetKeyDown(KeyCode.R) && nowRCD >= data.RCD) CastR();
        else if (canCast && Input.GetKeyDown(KeyCode.T) && nowTCD >= data.TCD) CastT();
        if (isCounter && Input.GetKeyDown(KeyCode.R))
            animator.SetTrigger("endR");
    }
    public override void Hurt(float damage)
    {
        if (isCounter)
        {
            counterDamage += damage;
            return;
        }
        base.Hurt(damage);
        EventCenter.Instance.TriggerEvent<float>(EventType.PlayerHPChange, nowHP / data.maxHP);
    }
    protected override void Dead()
    {
        base.Dead();
        EventCenter.Instance.TriggerEvent(EventType.PlayerDead);
    }
    public async void DeathSound()
    {
        await AudioManager.Instance.PlaySound("Jax_Death");
    }
    public async void WinSound()
    {
        await AudioManager.Instance.PlaySound("Jax_Win");
    }
    async void PlayerWin()
    {
        isWin = true;
        animator.SetBool("isWin", true);
        var levelData = GameDataManager.Instance.nowLevelData;
        if (!GameDataManager.Instance.nowPlayerData.passedLevelsId.Contains(levelData.levelId))
        {
            GameDataManager.Instance.nowPlayerData.passedLevelsId.Add(levelData.levelId);
            GameDataManager.Instance.SavePlayerDatas();
        }
        await BattleFlow.ShowResultAsync(true, levelData.levelName);
    }
}
