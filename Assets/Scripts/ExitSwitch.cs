using UnityEngine;

// ExitSwitch: the mechanism that opens the final door (extra point!).
// The player steps on it. It only works once the player has collected enough coins
// (extra point!); otherwise it shows how many coins are still missing.
// Needs: a Collider with "Is Trigger" ticked.
public class ExitSwitch : MonoBehaviour
{
    public Door door;                      // the door this switch opens
    public Renderer switchRenderer;        // the switch's mesh, to change its colour
    public Color activatedColor = Color.green;
    public Material activatedMaterial;     // optional: a plain material to swap in when activated

    bool activated;

    void OnTriggerEnter(Collider other)
    {
        if (activated || !other.CompareTag("Player")) return;

        if (GameManager.Instance.ExitUnlocked)
        {
            activated = true;
            door.Open();
            if (switchRenderer != null)
            {
                if (activatedMaterial != null) switchRenderer.material = activatedMaterial; // swap the whole material
                else switchRenderer.material.color = activatedColor;                        // or just tint it
            }
            UIManager.Instance.ShowMessage("The exit is open!", 2f);
        }
        else
        {
            UIManager.Instance.ShowMessage("Locked! Collect " + GameManager.Instance.CoinsMissing + " more coins.", 2f);
        }
    }
}
