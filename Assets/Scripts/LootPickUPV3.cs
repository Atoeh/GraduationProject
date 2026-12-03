using System.Xml.Serialization;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class LootPickUpV3 : MonoBehaviour
{
    public ItemData itemData;
    public Sprite sprite;

    public GameObject cutScene;
    private GameObject cSInstance;
    private CutSceneScripts script;
    private Canvas canvas;

    [SerializeField] private UIManagerScriptV4 hud;

    private void OnDrawGizmos()
    {
        Gizmos.color = itemData.color;
        Gizmos.DrawSphere(transform.position, .5f);
    }

    private void Start()
    {
        sprite = itemData.sprite;
        canvas= GetComponentInChildren<Canvas>();

        if (sprite != null)
        {
            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(canvas.transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = new Vector3(2 ,2 ,1);

            SpriteRenderer spriteRenderer = visual.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = itemData.sprite;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag ("Player"))
        {
            if (cutScene != null)
            {
                UIManagerScriptV4.Instance.StartCutScene(cutScene, this);
            }
            else
            {
                PickUpItem();
            }
        }
    }

    //Seperate functions so that a cutscene can trigger it aswell
    public void PickUpItem()
    {
        //GameEvents.PickUpLoot(itemData);
        InventoryManager.Instance.PickupItem(itemData);
        Destroy(this.gameObject);
    }

    public void DestroyItem()
    {
        Destroy(this.gameObject);
    }
}
