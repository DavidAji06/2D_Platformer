using TMPro;
using UnityEngine;

// Counts collected crystals and opens the gate once there are enough.
public class CrystalLock : MonoBehaviour
{
    public Gate gate;
    public int crystalsNeeded = 3;
    public TMP_Text sign;
    public int Collected { get; private set; }

    public void CrystalCollected()
    {
        Collected++;
        if (Collected >= crystalsNeeded)
        {
            gate.Open();
        }
        if (sign != null)
        {
            sign.text = Collected >= crystalsNeeded ? "The gate is open!" : "Crystals " + Collected + " / " + crystalsNeeded;
        }
    }
}
