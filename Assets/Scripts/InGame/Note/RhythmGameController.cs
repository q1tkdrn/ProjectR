using System.Collections.Generic;
using UnityEngine;

public class RhythmGameController : MonoBehaviour
{
    public float maxSize = 10.0f;
    public float minSize = 0.0f; // 최소 크기 감지용 변수
    public float lineSize = 3.0f;
    public AudioClip effectSound;
    public AudioSource audioSource;
    public GameObject LULine;
    public GameObject LDLine;
    public GameObject RULine;
    public GameObject RDLine;

    private List<GameObject> notesLU;
    private List<GameObject> notesLD;
    private List<GameObject> notesRU;
    private List<GameObject> notesRD;
    private List<string> luKeys;
    private List<string> ldKeys;
    private List<string> ruKeys;
    private List<string> rdKeys;
    GameManagement gameManager;
    
    void Start()
    {
        gameManager = GameObject.Find("GameManagement").GetComponent<GameManagement>();
        luKeys = gameManager.luKeys;
        ldKeys = gameManager.ldKeys;
        ruKeys = gameManager.ruKeys;
        rdKeys = gameManager.rdKeys;
    }

    void Update()
    {
        notesLU = gameObject.GetComponent<NoteSync>().notesLU;
        notesLD = gameObject.GetComponent<NoteSync>().notesLD;
        notesRU = gameObject.GetComponent<NoteSync>().notesRU;
        notesRD = gameObject.GetComponent<NoteSync>().notesRD;
        CheckKeyInput(luKeys, notesLU, LULine);
        CheckKeyInput(ldKeys, notesLD, LDLine);
        CheckKeyInput(ruKeys, notesRU, RULine);
        CheckKeyInput(rdKeys, notesRD, RDLine);
    }
    void CheckKeyInput(List<string> keys, List<GameObject> notes, GameObject line)
    {
        foreach (string key in keys)
        {
            if (Input.GetKeyDown(key))
            {
                if (notes.Count > 0)
                {
                    GameObject firstNote = notes[0];
                    gameObject.GetComponent<NoteManager>().judge(firstNote);
                }
                audioSource.PlayOneShot(effectSound);
                break;
            }
            if (Input.GetKey(key))
            {
                SetLineColor(line, 0.5f);
                break;
            }
            else
            {
                SetLineColor(line, 1f);
            }
        }
    }

    void SetLineColor(GameObject line, float alpha)
    {
        SpriteRenderer sr = line.GetComponent<SpriteRenderer>();
        Color newColor = sr.color;
        newColor.a = alpha;
        sr.color = newColor;
    }
}