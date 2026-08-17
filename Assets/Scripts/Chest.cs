using System.Collections;
using UnityEngine;

public class Chest : InteractableBase
{
    [Header("Лид и цель")]
    [SerializeField] private Transform Lid;
    [SerializeField] private Transform Target;

    [Header("Настройки движения")]
    [SerializeField] private float Speed = 3f;
    [SerializeField] private bool UseLocal = true;

    private Coroutine _anim;
    private bool _isOpen;
    private Vector3 _startPos;
    private Quaternion _startRot;
    private Vector3 _targetPos;
    private Quaternion _targetRot;

    protected override void Awake()
    {
        base.Awake();

        if (Lid == null) return;

        if (UseLocal)
        {
            _startPos = Lid.localPosition;
            _startRot = Lid.localRotation;

            if (Target != null)
            {
                _targetPos = Target.localPosition;
                _targetRot = Target.localRotation;
            }
            else
            {
                _targetPos = _startPos;
                _targetRot = _startRot;
            }
        }
        else
        {
            _startPos = Lid.position;
            _startRot = Lid.rotation;

            if (Target != null)
            {
                _targetPos = Target.position;
                _targetRot = Target.rotation;
            }
            else
            {
                _targetPos = _startPos;
                _targetRot = _startRot;
            }
        }
    }

    public override void Interact()
    {
        if (!CanInteract) return;
        if (Lid == null) return;

        if (_anim != null) StopCoroutine(_anim);
        _anim = StartCoroutine(MoveLid(!_isOpen));
    }

    private IEnumerator MoveLid(bool open)
    {
        _isOpen = open;

        Vector3 fromPos = UseLocal ? Lid.localPosition : Lid.position;
        Quaternion fromRot = UseLocal ? Lid.localRotation : Lid.rotation;
        Vector3 toPos = open ? _targetPos : _startPos;
        Quaternion toRot = open ? _targetRot : _startRot;

        float t = 0f;
        float duration = Mathf.Max(0.01f, 1f / Mathf.Max(0.0001f, Speed));

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            if (UseLocal)
            {
                Lid.localPosition = Vector3.Lerp(fromPos, toPos, t);
                Lid.localRotation = Quaternion.Slerp(fromRot, toRot, t);
            }
            else
            {
                Lid.position = Vector3.Lerp(fromPos, toPos, t);
                Lid.rotation = Quaternion.Slerp(fromRot, toRot, t);
            }
            yield return null;
        }

        if (UseLocal)
        {
            Lid.localPosition = toPos;
            Lid.localRotation = toRot;
        }
        else
        {
            Lid.position = toPos;
            Lid.rotation = toRot;
        }

        _anim = null;
    }
}
