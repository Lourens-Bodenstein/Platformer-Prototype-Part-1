using UnityEngine;
using TMPro;
using static Unity.Burst.Intrinsics.X86.Avx;

public class CollManager : MonoBehaviour
{
    public int Collections;
    public TMP_Text invText;

    void start()
    {
        invText.text = "Inventory: " + Collections;
    }

    public void ChangeInv(int amount)
    {
        Collections += amount;
        invText.text = "Inventory: " + Collections;
    }
}
