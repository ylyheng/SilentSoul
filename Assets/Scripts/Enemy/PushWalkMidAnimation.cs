using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PushWalkMidAnimation : MonoBehaviour
{
    [Tooltip("When to pause (0 = start, 0.5 = halfway through, 1 = end)")]
    [Range(0f, 1f)]
    public float stopAtProgress = 0.5f;

    private Animator _animator;
    private bool _hasStopped = false;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (_hasStopped) return;

        // normalizedTime tracks how far along the current animation state is (0 to 1)
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.normalizedTime >= stopAtProgress)
        {
            _animator.speed = 0f; // Freezes the character right in that pose
            _hasStopped = true;
        }
    }
}