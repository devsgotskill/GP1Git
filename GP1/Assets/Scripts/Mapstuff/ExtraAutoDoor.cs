using UnityEngine;

public class ExtraAutoDoor : SlidingAutoDoor
{
    [SerializeField] private KeyCard keycard;

    public override void UpdateAutoDoor()
    {
        if (!keycard.keycard_acquired)
            return;

        base.UpdateAutoDoor();
    }
}
