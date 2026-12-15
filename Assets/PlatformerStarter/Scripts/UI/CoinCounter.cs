// Shows the GameManager's Hearts on the screen (the HUD in each level).
using TMPro;
using UnityEngine;

namespace PlatformerStarter
{
    public class HeartCounter : MonoBehaviour
    {
        [SerializeField] private TMP_Text coinText;

        private void Update()
        {
            if (GameManager.Instance == null)
            {
                return;
            }
            coinText.text = "Hearts: " + GameManager.Instance.Coins;
        }
    }
}
