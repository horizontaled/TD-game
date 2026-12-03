using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class CardTest : MonoBehaviour
{
    public GameObject card0Prefab;
    public GameObject card1Prefab;
    public GameObject card2Prefab;
    GameObject selectedPrefab;
    public int card0Cost = 15;
    public int card1Cost = 25;
    public int card2Cost = 30;
    int selectedCost;
    [SerializeField] LayerMask pathMask;
    [SerializeField] private InputActionReference cardselction1Action;
    [SerializeField] private InputActionReference cardselction2Action;
    [SerializeField] private InputActionReference cardselction3Action;
    [SerializeField] private InputActionReference cancelKey3Action;
    public AudioClip placeSound;
    public AudioClip LockSound;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        root.Q("card-0").RegisterCallback<ClickEvent>(e => SelectCard(card0Prefab, card0Cost));
        root.Q("card-1").RegisterCallback<ClickEvent>(e => SelectCard(card1Prefab, card1Cost));
        root.Q("card-2").RegisterCallback<ClickEvent>(e => SelectCard(card2Prefab, card2Cost));

        cardselction1Action.action.Enable();
        cardselction2Action.action.Enable();
        cardselction3Action.action.Enable();
        cancelKey3Action.action.Enable();
    }

    void OnDisable()
    {
        cardselction1Action.action.Disable();
        cardselction2Action.action.Disable();
        cardselction3Action.action.Disable();
        cancelKey3Action.action.Disable();
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (cardselction1Action.action.WasPressedThisFrame())
            SelectCard(card0Prefab, card0Cost);

        if (cardselction2Action.action.WasPressedThisFrame())
            SelectCard(card1Prefab, card1Cost);

        if (cardselction3Action.action.WasPressedThisFrame())
            SelectCard(card2Prefab, card2Cost);

        if (selectedPrefab != null &&
            (cancelKey3Action.action.WasPressedThisFrame() || mouse.rightButton.wasPressedThisFrame))
        {
            selectedPrefab = null;
            Debug.Log("Selection cancelled");
            return;
        }

        if (selectedPrefab == null || !mouse.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePos = mouse.position.ReadValue();

        if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit))
        {
            if ((pathMask.value & (1 << hit.collider.gameObject.layer)) != 0)
            {
                Debug.Log("You Can't place here");
                return;
            }

            if (!Energysystem.instance.Use(selectedCost))
            {
                if (LockSound != null) AudioSource.PlayClipAtPoint(LockSound, Camera.main.transform.position);
                Debug.Log("Not enough energy");
                selectedPrefab = null;
                return;
            }

            GameObject newtower = Instantiate(selectedPrefab, hit.point, Quaternion.identity);
            var pos = newtower.transform.position;
            pos.y = 0.12f;
            newtower.transform.position = pos;
            if (placeSound != null) AudioSource.PlayClipAtPoint(placeSound, Camera.main.transform.position);
            selectedPrefab = null;
        }
    }

    void SelectCard(GameObject card, int cost)
    {
        selectedPrefab = card;
        selectedCost = cost;
        Debug.Log($"Selected {card.name}");
    }
}