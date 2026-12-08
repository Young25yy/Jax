using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Character : MonoBehaviour
{
    public CharacterData data;
    public CharacterController cc;
    public Animator animator;
    
    protected float acceleration = 20f;
    protected float rotateSpeed = 12f;
    protected float gravity = -20f;
    protected float verticalVelocity;
    protected float nowAttack;
    protected float nowDefense;
    protected float nowHP;
    protected float nowSpeed;
    protected float maxSpeed;
    protected float nowQCD;
    protected float nowECD;
    protected float nowRCD;
    protected float nowTCD;
    protected float nowAttackSpeed;
    protected float nowAttackCD;
    protected int attackCount;
    protected int attackTypeCount;
    protected bool isDead;
    protected bool isWin;
    public bool canMove;
    public bool canAttack;
    public bool canCast;
    protected virtual void Start()
    {
        
        if (data == null)
        {
            Debug.LogError($"[Character] '{name}' 未配置 CharacterData，已禁用该角色避免空引用");
            enabled = false;
            return;
        }

        nowAttack = data.attack;
        nowDefense = data.defense;
        nowHP = data.maxHP;
        nowSpeed = 0;
        maxSpeed = data.speed;
        nowQCD = data.QCD;
        nowECD = data.ECD;
        nowRCD = data.RCD;
        nowTCD = data.TCD;
        nowAttackSpeed = data.attackSpeed;
        nowAttackCD = data.attackCD;
        attackCount = 0;
        attackTypeCount = 2;
        isDead = false;
        canMove = true;
        canAttack = true;
        canCast = true;
    }

    protected virtual void Update()
    {
        if (isDead || isWin) return;
        Move();
        TickSkillCooldowns();
        CastSkills();
        Attack();
    }

    /// <summary>
    /// 统一推进四个技能 CD（Jax / Volibear 原先各写了一遍）。
    /// </summary>
    protected void TickSkillCooldowns()
    {
        nowQCD = Mathf.Min(nowQCD + Time.deltaTime, data.QCD);
        nowECD = Mathf.Min(nowECD + Time.deltaTime, data.ECD);
        nowRCD = Mathf.Min(nowRCD + Time.deltaTime, data.RCD);
        nowTCD = Mathf.Min(nowTCD + Time.deltaTime, data.TCD);
    }

    // ---- 技能冷却比例（1 = 已就绪），给 HUD 直接读取，角色不再主动推 UI 数据 ----
    public float QCooldownPercent => Percent(nowQCD, data.QCD);
    public float ECooldownPercent => Percent(nowECD, data.ECD);
    public float RCooldownPercent => Percent(nowRCD, data.RCD);
    public float TCooldownPercent => Percent(nowTCD, data.TCD);

    private static float Percent(float current, float max)
    {
        if (max <= 0f) return 1f;
        return Mathf.Clamp01(current / max);
    }

    protected virtual void Attack()
    {
        
    }
    public virtual void Hurt(float damage)
    {
        if(nowHP <= 0) return;
        // 百分比减伤：防御按 100 为基准折算，避免低系数技能被固定减伤吃光
        // （防御 10 时减免 9.1%，防御 100 时减免 50%）
        float mitigation = nowDefense / (100f + Mathf.Max(0f, nowDefense));
        float realDamage = damage * (1f - mitigation);
        if (realDamage < 0) realDamage = 0;
        nowHP -= realDamage;
        if(nowHP <= 0)
        {
            nowHP = 0;
            Dead();
        }
    }
    protected virtual void Dead()
    {
        isDead = true;
        animator.SetBool("isDead", isDead);
        print(data.name + "死掉了");
    }
    protected virtual void CastSkills()
    {
        
    }
    protected virtual void CastQ()
    {
        
    }
    protected virtual void CastE()
    {
        
    }
    protected virtual void CastR()
    {
        
    }
    protected virtual void CastT()
    {
        
    }
    protected virtual void Move()
    {
        
    }
    
    public void BanMove()
    {
        canMove = false;
        nowSpeed = 0f;
        animator.SetFloat("speed", nowSpeed / data.speed);
    }
    public void AllowMove()
    {
        canMove = true;
    }
    public void BanCast()
    {
        canCast = false;
    }
    public void AllowCast()
    {
        canCast = true;
    }
    public void BanAttack()
    {
        canAttack = false;
    }
    public void AllowAttack()
    {
        canAttack = true;
    }
}