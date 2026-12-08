using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Volibear 的四个技能：动画触发（CastX）与 Animation Event 伤害回调（XDamage）。
/// 拆成 partial 文件只是为了让 Volibear.cs 保持可读，逻辑与原本一致。
/// </summary>
public partial class Volibear
{
    // ================= Q：攻城重击 =================
    protected override void CastQ()
    {
        base.CastQ();
        animator.SetTrigger("Q");
        nowQCD = 0;
        BanMove();
        BanCast();
        BanAttack();
    }

    public async void QDamage()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position + transform.up + transform.forward * 1.5f,
                               new Vector3(1.5f, 1f, 1.5f), transform.rotation, 1 << LayerMask.NameToLayer("Player"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 1.5f);
        }
        await AudioManager.Instance.PlaySound("Volibear_Q");
    }

    // ================= E：两段斩击（第二段吸血） =================
    protected override void CastE()
    {
        base.CastE();
        animator.SetTrigger("E");
        nowECD = 0;
        BanMove();
        BanCast();
        BanAttack();
    }

    public async void EDamage1()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position + transform.up + transform.forward * 1.5f,
                               new Vector3(1.5f, 1f, 1.5f), transform.rotation, 1 << LayerMask.NameToLayer("Player"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 0.75f);
        }
        await AudioManager.Instance.PlaySound("Volibear_E1");
    }

    public async void EDamage2()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position + transform.up + transform.forward * 1.5f,
                               new Vector3(1.5f, 1f, 1.5f), transform.rotation, 1 << LayerMask.NameToLayer("Player"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 0.75f);
            nowHP += 0.1f * data.maxHP;
            EventCenter.Instance.TriggerEvent<float>(EventType.EnemyHPChange, nowHP / data.maxHP);
        }
        await AudioManager.Instance.PlaySound("Volibear_E2");
    }

    // ================= R：范围震击 =================
    protected override async void CastR()
    {
        base.CastR();
        animator.SetTrigger("R");
        nowRCD = 0;
        BanMove();
        BanCast();
        BanAttack();
        await AudioManager.Instance.PlaySound("Volibear_R");
    }

    public void RDamage()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position + transform.up,
                               10f, 1 << LayerMask.NameToLayer("Player"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 1.5f);
        }
    }

    // ================= T：狂暴（变大 + 攻防翻倍 10 秒） =================
    protected override async void CastT()
    {
        base.CastT();
        animator.SetTrigger("T");
        nowTCD = 0;
        BanMove();
        BanCast();
        BanAttack();
        await AudioManager.Instance.PlaySound("Volibear_T");

        ScaleTo(Vector3.one * 2f);
        nowAttack = data.attack * 2f;
        nowDefense = data.defense * 2f;

        await UniTask.WaitForSeconds(10f);
        if (this == null) return;

        nowAttack = data.attack;
        nowDefense = data.defense;
        ScaleTo(Vector3.one);
    }

    private async void ScaleTo(Vector3 target)
    {
        Vector3 start = transform.localScale;
        float t = 0f;
        const float duration = 1.5f;
        while (t < duration)
        {
            if (this == null) return;
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(start, target, t / duration);
            await UniTask.Yield(PlayerLoopTiming.Update);
        }
        transform.localScale = target;
    }

    public void TDamage()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position + transform.up,
                               10f, 1 << LayerMask.NameToLayer("Player"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 5f);
        }
    }

    // ================= 普攻命中 =================
    public async void AttackDamage()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position + transform.up + transform.forward * 1.5f,
                               new Vector3(1.5f, 1f, 1.5f), transform.rotation, 1 << LayerMask.NameToLayer("Player"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 1f);
        }
        await AudioManager.Instance.PlaySound("Volibear_Attack" + (attackCount - 1) % attackTypeCount);
    }
}
