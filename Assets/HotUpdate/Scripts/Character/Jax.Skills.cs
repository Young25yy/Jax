using Cysharp.Threading.Tasks;
using UnityEngine;
public partial class Jax
{
    protected override async void CastQ()
    {
        base.CastQ();
        animator.SetTrigger("Q");
        nowQCD = 0;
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
        public void RDamage()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position + transform.up,
                               2f, 1 << LayerMask.NameToLayer("Enemy"));
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(nowAttack * 0.5f + counterDamage * 0.5f);
        }
    }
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
    public async void AttackDamage()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position + transform.up + transform.forward,
                                new Vector3(1f, 1f, 1f), transform.rotation, 1 << LayerMask.NameToLayer("Enemy"));
        bool heavyHit = ((attackCount - 1) % attackTypeCount) == 2;
        float damage = heavyHit ? nowAttack * 1.2f : nowAttack;
        foreach (var collider in colliders)
        {
            collider.GetComponent<Character>()?.Hurt(damage);
        }
        await AudioManager.Instance.PlaySound("Jax_Attack" + (attackCount - 1) % attackTypeCount);
    }
}
