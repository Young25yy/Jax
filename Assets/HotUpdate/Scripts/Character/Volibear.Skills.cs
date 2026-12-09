using Cysharp.Threading.Tasks;
using UnityEngine;
public partial class Volibear
{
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
