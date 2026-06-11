using UnityEngine;

public class TowerBlock : MonoBehaviour
{
    private HouseDropper _dropper;
    private bool _hasLanded = false; // The gatekeeper variable

    public void Setup(HouseDropper dropper)
    {
        _dropper = dropper;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // CRITICAL CHECK: If this block has already landed once, exit immediately!
        if (_hasLanded) return;

        // If it hasn't landed yet, this is its very first impact
        _hasLanded = true;

        // Notify the dropper exactly ONCE
        if (_dropper != null)
        {
            _dropper.HandleBlockLanding(gameObject);
        }
    }
}