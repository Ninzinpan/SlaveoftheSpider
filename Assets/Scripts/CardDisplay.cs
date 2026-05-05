using UnityEngine;
using UnityEngine.UI; // Imageコンポーネント用
using TMPro;          // TextMeshPro用
using UnityEngine.EventSystems; // クリック処理用

public class CardDisplay : MonoBehaviour,IPointerClickHandler
{
    [Header("UI Parts (Drag & Drop here)")]
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI typeText;       // 新規追加
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Image cardArtImage;             // カードの絵（今回は背景兼メイン画像）

    // 外部からこのカードが何のデータか参照するためのプロパティ
    public CardData CardData { get; private set; }

    public event System.Action<CardDisplay> OnCardClicked; // カードがクリックされたときのイベント（BattleManagerで購読するため）


    /// <summary>
    /// データを注入して表示を更新するメインメソッド
    /// </summary>
    public void Setup(CardData data)
    {
        // 安全装置1: データがない場合はエラーを出して中断
        if (data == null)
        {
            Debug.LogError("CardDisplay: データがnullです");
            return;
        }
        

        // データを保持（後でクリック処理などに使う）
        CardData = data;

        // --- テキストの反映 ---
        
        // 安全装置2: インスペクタでの設定忘れチェック (?. は「nullじゃなければ実行」)
        costText?.SetText(data.Cost.ToString());
        nameText?.SetText(data.CardName);
        typeText?.SetText(data.Type.ToString());
        descriptionText?.SetText(data.Description);



        // --- 画像の反映 ---
        if (cardArtImage != null && data.Icon != null)
        {
            cardArtImage.sprite = data.Icon;
        }
    }

    private void Start()
    {
    
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // BattleManagerに「このカード (this) が押されたよ」と報告
// 【追加】左クリック以外（右クリック、中クリック）なら処理を中断する
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            Debug.Log($"CardDisplay: {eventData.button} は無視されました。");
            return;
        }
        OnCardClicked?.Invoke(this);
        
    }

}