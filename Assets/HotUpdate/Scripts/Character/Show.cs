using Cysharp.Threading.Tasks;
using UnityEngine;
public class Show : MonoBehaviour
{
    Animator animator;
    async void Start()
    {
        animator = GetComponent<Animator>();
        await PlayAn();
    }
    async UniTask PlayAn()
    {
        while (true)
        {
            try
            {
                await UniTask.WaitUntil(() =>
                animator.GetCurrentAnimatorStateInfo(0).IsName("Idle")
                && !animator.IsInTransition(0));
                animator.SetInteger("Index", Random.Range(1, 7));
                await UniTask.WaitUntil(() =>
                !animator.GetCurrentAnimatorStateInfo(0).IsName("Idle")
                || animator.IsInTransition(0));
                await UniTask.WaitUntil(() =>
                animator.GetCurrentAnimatorStateInfo(0).IsName("Idle")
                && !animator.IsInTransition(0));
                animator.SetInteger("Index", 0);
                await UniTask.Delay(10000);
            }
            catch
            {
                return;
            }
        }
    }
}
