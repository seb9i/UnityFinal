using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Visuals : MonoBehaviour
{
    private LineRenderer lineRenderer;
    public float lineWidth = 0.1f;
    public GameObject basketball;
    public int segmentCount = 30;
    public Vector2 worldTargetPos;
    public Vector2 ballPosition;
    
    void Awake() 
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.useWorldSpace = true;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;
    }

    void Update()
    {
        
        ballPosition = new Vector2(basketball.transform.position.x, basketball.transform.position.y);
        
        if (Mouse.current != null)
        {
            Vector2 screenPosition = Mouse.current.position.ReadValue();
            Vector2 mouseScreenPos = new Vector3(screenPosition.x + 25, screenPosition.y - 15, Mathf.Abs(Camera.main.transform.position.z));
            worldTargetPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);

            
            DrawQuadraticCurve(ballPosition, worldTargetPos, worldTargetPos.y);


        }
        
    }

    public void toggleVisuals(bool toggle)
    {
        if (toggle)
        {
            makeLineVisible();
        }
        else
        {
            makeLineInvisible();
        }
    }

    public void makeLineInvisible()
    {
        lineRenderer.enabled = false;
    }

    public void makeLineVisible()
    {
        lineRenderer.enabled = true;
    }
    public void DrawQuadraticCurve(Vector2 startPos, Vector2 endPos, float peakHeight)
    {
		Vector2 midPoint = (startPos + endPos) * 0.5f;
        midPoint.y = peakHeight;

        lineRenderer.positionCount = segmentCount + 1;

        for (int i = 0; i <= segmentCount; i++)
        {
            float t = (float)i / segmentCount;
            
            Vector2 p1 = Vector2.Lerp(startPos, midPoint, t);
            Vector2 p2 = Vector2.Lerp(midPoint, endPos, t);
            lineRenderer.SetPosition(i, Vector2.Lerp(p1, p2, t));
        }
		
        
    }

    
}
