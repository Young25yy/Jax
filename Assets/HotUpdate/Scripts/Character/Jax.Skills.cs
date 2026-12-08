using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Jax 的四个技能：动画触发（CastX）与 Animation Event 伤害回调（XDamage）。
/// 拆成 partial 文件只是为了让 Jax.cs 保持可读，逻辑与原本一致。
/// </summary>
public partial class Jax
{
    // ================= Q：冲刺 =================
    protected override async void CastQ()
    {
        base.CastQ();
        animator.SetTrigger("Q");
        nowQCD = 0;

        // 动画事件 BanCast 之后开始位移，直到动作结束 AllowCast
        await UniTask.WaitUntil(() => canCast == false);
        while (canCast == false)
        {
            cc.Move(transform.forward * 15f * Time.deltaTime);
            await UniTask.Yield();
        }
    }

    public async void QDamage()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position + transform.up * 0.5f,
                               new Vector3(1.5f, 0.5f, 1.5f), transform.rotation, 1 << LayerMask.NameToLayer("Enemy"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 0.5f);
        }
        await AudioManager.Instance.PlaySound("Jax_Q");
    }

    // ================= E：范围伤害 =================
    protected override void CastE()
    {
        base.CastE();
        animator.SetTrigger("E");
        nowECD = 0;
    }

    public async void EDamage()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position + transform.up + transform.forward,
                               new Vector3(1f, 1f, 1f), transform.rotation, 1 << LayerMask.NameToLayer("Enemy"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 1.5f);
        }
        await AudioManager.Instance.PlaySound("Jax_E");
    }

    // ================= R：反击蓄伤 =================
    protected override void CastR()
    {
        base.CastR();
        animator.SetTrigger("R");
        nowRCD = 0;
    }

    public async void InR()
    {
        isCounter = true;
        counterDamage = 0;
        await AudioManager.Instance.PlaySound("Jax_R1");
    }

    public async void OutR()
    {
        isCounter = false;
        await AudioManager.Instance.PlaySound("Jax_R2");
    }

    /// <summary>反击结算：基础伤害 + 蓄到的伤害的一半</summary>
    public void RDamage()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position + transform.up,
                               2f, 1 << LayerMask.NameToLayer("Enemy"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 0.5f + counterDamage * 0.5f);
        }
    }

    // ================= T：狂暴 =================
    protected override async void CastT()
    {
        base.CastT();
        animator.SetTrigger("T");
        nowTCD = 0;
        await AudioManager.Instance.PlaySound("Jax_T");

        maxSpeed = data.speed * 1.5f;
        nowAttackSpeed = data.attackSpeed * 2f;
        attackTypeCount = 3;

        await UniTask.WaitForSeconds(10f);
        if (this == null) return;

        maxSpeed = data.speed;
        nowAttackSpeed = data.attackSpeed;
        attackTypeCount = 2;
    }

    public void TDamage()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position + transform.up,
                               2f, 1 << LayerMask.NameToLayer("Enemy"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 0.5f);
        }
    }

    // ================= 普攻命中 =================
    public async void AttackDamage()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position + transform.up + transform.forward,
                                new Vector3(1f, 1f, 1f), transform.rotation, 1 << LayerMask.NameToLayer("Enemy"));

        // T 状态下第三段普攻（attackType==2）额外 1.2 倍
        bool heavyHit = ((attackCount - 1) % attackTypeCount) == 2;
        float damage = heavyHit ? nowAttack * 1.2f : nowAttack;
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(damage);
        }

        await AudioManager.Instance.PlaySound("Jax_Attack" + (attackCount - 1) % attackTypeCount);
    }
}
