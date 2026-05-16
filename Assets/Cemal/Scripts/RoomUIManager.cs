using UnityEngine;
using UnityEngine.UI;

public class RoomUIManager : MonoBehaviour
{
    public static RoomUIManager Instance;

    [System.Serializable]
    public class RoomUIButton
    {
        public Button button;
        public Image image;

        [Header("Assetlerin")]
        public Sprite lockedSprite;          // Elindeki "Unlocked" (Renksiz) görsel buraya
        public Sprite openedIdleSprite;      // Elindeki "Hover" (Renkli) görsel buraya
        public Sprite openedPressedSprite;   // Elindeki "Pressed" görsel buraya
    }

    public RoomUIButton[] roomButtons;

    private void Awake()
    {
        Instance = this;
    }

    public void RefreshButtons()
    {
        for (int i = 0; i < roomButtons.Length; i++)
        {
            // RoomManager'dan level durumunu kontrol et
            Room room = RoomManager.Instance.rooms[i];
            RoomUIButton ui = roomButtons[i];

            bool isReached = room.isUnlocked; // Level'a ulaşıldı mı?

            SpriteState state = new SpriteState();

            if (isReached)
            {
                // LEVEL AÇILMIŞSA (Renkli ve Tıklanabilir)
                ui.button.interactable = true;
                ui.image.sprite = ui.openedIdleSprite; // Ana görünüş renkli (hover görselin)

                state.highlightedSprite = ui.openedIdleSprite; 
                state.pressedSprite = ui.openedPressedSprite;  // Tıklayınca pressed görseli
                state.selectedSprite = ui.openedIdleSprite;
            }
            else
            {
                // LEVEL KİLİTLİYSE (Renksiz ve Tıklanamaz)
                ui.button.interactable = false; 
                ui.image.sprite = ui.lockedSprite; // Elindeki renksiz görsel

                // Kilitliyken hiçbir efekt olmasın
                state.highlightedSprite = ui.lockedSprite;
                state.pressedSprite = ui.lockedSprite;
            }

            ui.button.spriteState = state;
        }
    }
}