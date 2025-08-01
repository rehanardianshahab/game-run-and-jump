using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PointLabelScript : MonoBehaviour
{
    // Start is called before the first frame update
    public enum objectType { TextMeshPro = 0, TextMeshProUGUI = 1 };
    public GameObject player;

    public objectType ObjectType;
    public bool isStatic;

    private TMP_Text m_text;
    private PointsManagerScript pointManager;
    //private TMP_InputField m_inputfield;


    private const string k_label = "Your poin : <#0080ff>{0}</color>/{1}";
    private int count = 0;

    void Awake()
    {
        // Hapus CanvasRenderer jika ada — hanya jika bukan TMP UGUI
        if (ObjectType == objectType.TextMeshPro)
        {
            var canvasRenderer = GetComponent<CanvasRenderer>();
            if (canvasRenderer != null)
                DestroyImmediate(canvasRenderer);
        }

        // Tambahkan komponen TMP sesuai tipe
        if (ObjectType == objectType.TextMeshPro)
            m_text = GetComponent<TextMeshPro>() ?? gameObject.AddComponent<TextMeshPro>();
        else
            m_text = GetComponent<TextMeshProUGUI>() ?? gameObject.AddComponent<TextMeshProUGUI>();

        m_text.fontSize = 250;
    }


    void Start()
    {
        pointManager = FindObjectOfType<PointsManagerScript>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if(player) {
            PlayerScript ps = player.GetComponent<PlayerScript>();
            if (!isStatic)
            {
                m_text.SetText(k_label, count, pointManager.TotalListPoin());
                count = ps.point;
            }
        }
    }
}
