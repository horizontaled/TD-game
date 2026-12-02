using UnityEngine;
using UnityEngine.UIElements;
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
    
    public AudioClip placeSound;
    public AudioClip LockSound;
    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        root.Q("card-0").RegisterCallback<ClickEvent>(e => SelectCard(card0Prefab,card0Cost));
        root.Q("card-1").RegisterCallback<ClickEvent>(e => SelectCard(card1Prefab,card1Cost));
        root.Q("card-2").RegisterCallback<ClickEvent>(e => SelectCard(card2Prefab,card2Cost));
    }
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Alpha1))
            SelectCard(card0Prefab,card0Cost);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            SelectCard(card1Prefab,card1Cost);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            SelectCard(card2Prefab,card2Cost);
    
        
        if (selectedPrefab != null && (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetMouseButtonDown(1)))
        { 
            selectedPrefab = null;
            Debug.Log("Selection cancelled");
            return;
        }  
            
            
        if (selectedPrefab == null || !Input.GetMouseButtonDown(0))
            return;
        
            
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit))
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
            var vector3 = newtower.transform.position;
            vector3.y = 0.12f;
            newtower.transform.position = vector3;
            if (placeSound != null) AudioSource.PlayClipAtPoint(placeSound, Camera.main.transform.position);
            selectedPrefab = null;
            
        }
    }
    
    void SelectCard(GameObject card,int cost)
    {
        selectedPrefab = card;
        selectedCost = cost;
        Debug.Log($"Selected {card.name}");
    }
}