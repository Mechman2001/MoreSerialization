using UnityEngine;

[ExecuteAlways]
public class GUIDObject : MonoBehaviour
{
    [SerializeField] private string _GUID = string.Empty;

    private void OnEnable()
    {
        if(_GUID == string.Empty)
        {
            GenerateGuid();
        }
    }

    private void Start()
    {
        if (_GUID == string.Empty)
        {
            GenerateGuid();
        }

        GUIDRegistry.Register(_GUID, transform);
    }


    [ContextMenu("Generate GUID")]
    public void GenerateGuid()
    {
        _GUID = System.Guid.NewGuid().ToString();
    }
}
