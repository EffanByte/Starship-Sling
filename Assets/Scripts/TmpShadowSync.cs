using TMPro;
using UnityEngine;

public class TmpShadowSync : MonoBehaviour
{
    public TMP_Text source;
    public TMP_Text shadow;

    private void LateUpdate()
    {
        if (source == null || shadow == null) return;
        if (shadow.text != source.text)
        {
            shadow.text = source.text;
        }
    }
}
