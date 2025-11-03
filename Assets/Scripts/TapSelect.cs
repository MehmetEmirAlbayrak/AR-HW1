using UnityEngine;

public class TapSelect : MonoBehaviour
{
    [Header("Filter")]
    public LayerMask selectable;

    [Header("Materials")]
    public Material normalMat;
    public Material highlightMat;

    [Header("Movement Settings")]
    public float moveDistance = 5f;  // raycast mesafesi
    public float smoothSpeed = 10f;  // hareket yumuşaklığı

    Renderer currentRend;
    Transform currentTransform;      // seçili objenin transform'u
    Material[] original;             // orijinal materyaller (tüm slotlar)
    bool hasSelection;
    bool isDragging;                 // sürükleme durumu
    Vector3 targetPosition;          // hedef pozisyon
    Vector3 offset;                  // obje ile tıklama noktası arası fark

    void Update()
    {
        // parmak ya da mouse basıldığında
        bool pressed = (Input.touchCount == 1 && Input.touches[0].phase == TouchPhase.Began)
                       || Input.GetMouseButtonDown(0);
        
        // parmak ya da mouse bırakıldığında
        bool released = (Input.touchCount == 1 && Input.touches[0].phase == TouchPhase.Ended)
                        || Input.GetMouseButtonUp(0);

        // parmak ya da mouse hareket ederken
        bool moving = (Input.touchCount == 1 && Input.touches[0].phase == TouchPhase.Moved)
                      || Input.GetMouseButton(0);

        Vector2 pos = (Input.touchCount > 0) ? Input.touches[0].position : (Vector2)Input.mousePosition;
        Ray ray = Camera.main.ScreenPointToRay(pos);

        // Yeni seçim yap
        if (pressed)
        {
            if (Physics.Raycast(ray, out var hit, 20f, selectable))
            {
                Select(hit.collider, hit.point);
            }
            else
            {
                Deselect();
            }
        }

        // Seçili objeyi sürükle
        if (hasSelection && moving && isDragging)
        {
            // Kamera yönünde bir düzlem üzerinde hareket ettir
            Vector3 mouseWorldPos = GetMouseWorldPosition(pos);
            if (mouseWorldPos != Vector3.zero)
            {
                targetPosition = mouseWorldPos + offset;
            }
        }

        // Bırakıldığında sürüklemeyi durdur
        if (released)
        {
            isDragging = false;
        }

        // Yumuşak hareket
        if (hasSelection && currentTransform != null)
        {
            currentTransform.position = Vector3.Lerp(
                currentTransform.position, 
                targetPosition, 
                Time.deltaTime * smoothSpeed
            );
        }
    }

    Vector3 GetMouseWorldPosition(Vector2 screenPos)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        // Kameradan moveDistance mesafede bir nokta bul
        if (currentTransform != null)
        {
            float distance = Vector3.Distance(Camera.main.transform.position, currentTransform.position);
            return ray.GetPoint(distance);
        }
        return ray.GetPoint(moveDistance);
    }

    void Select(Collider col, Vector3 hitPoint)
    {
        // önceki seçimi eski haline döndür
        Deselect();

        currentRend = col.GetComponent<Renderer>() ?? col.GetComponentInParent<Renderer>();
        if (!currentRend) return;

        currentTransform = col.transform.root; // En üst parent'ı al, yoksa kendi transform'u

        // orijinal materyalleri sakla
        original = currentRend.sharedMaterials;

        // tüm slotları highlight ile değiştir
        var arr = new Material[original.Length];
        for (int i = 0; i < arr.Length; i++) arr[i] = highlightMat;
        currentRend.sharedMaterials = arr;

        // Hedef pozisyonu ve offset'i ayarla
        targetPosition = currentTransform.position;
        offset = currentTransform.position - hitPoint;
        
        hasSelection = true;
        isDragging = true;
    }

    public void Confirm()
    {
        // highlight kalıcı olsun (instance'la)
        if (!hasSelection || currentRend == null) return;
        var arr = currentRend.materials; // instanced array
        for (int i = 0; i < arr.Length; i++) arr[i].CopyPropertiesFromMaterial(highlightMat);
        currentRend.materials = arr;
        ClearTemp();
    }

    void Deselect()
    {
        if (currentRend != null && original != null)
            currentRend.sharedMaterials = original;
        ClearTemp();
    }

    void ClearTemp()
    {
        currentRend = null;
        currentTransform = null;
        original = null;
        hasSelection = false;
        isDragging = false;
    }
}
