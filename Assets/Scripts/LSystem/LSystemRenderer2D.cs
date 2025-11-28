using System.Collections.Generic;
using UnityEngine;

public class LSystemRenderer2D : MonoBehaviour
{
    [Header("Line Settings")]
    public LineRenderer linePrefab;   
    public Transform lineParent;     

    [Header("Leaf Settings")]
    public bool enableLeaves = true;
    public GameObject leafPrefab;    
    public Transform leafParent;     

    [Tooltip("Z position for all lines and leaves (keeps them visible to camera)")]
    public float zPlane = 0f;

    readonly List<LineRenderer> _spawnedLines = new List<LineRenderer>();
    readonly List<GameObject>   _spawnedLeaves = new List<GameObject>();

    // ------- Bounds tracking for auto-framing -------
    public bool   HasBounds  { get; private set; }
    public Bounds LastBounds { get; private set; }

    struct TurtleState
    {
        public Vector3 position;
        public float rotation;
    }

    /// <summary>Clear previously drawn lines & leaves.</summary>
    public void Clear()
    {
        foreach (var lr in _spawnedLines)
        {
            if (lr) Destroy(lr.gameObject);
        }
        _spawnedLines.Clear();

        foreach (var leaf in _spawnedLeaves)
        {
            if (leaf) Destroy(leaf.gameObject);
        }
        _spawnedLeaves.Clear();

        HasBounds = false;
        LastBounds = new Bounds();
    }

    /// <summary>Render the L-system command string as 2D lines on XY plane.</summary>
    public void Render(string commands, float angleDeg, float stepLength)
    {
        Clear();

        if (string.IsNullOrEmpty(commands) || !linePrefab)
        {
            Debug.LogWarning("[LSystemRenderer2D] Nothing to render or linePrefab not set.");
            return;
        }

        Vector3 pos = new Vector3(0f, 0f, zPlane);
        float rot   = 90f; // start pointing 'up' (positive Y)

        var stack = new Stack<TurtleState>();

        for (int i = 0; i < commands.Length; i++)
        {
            char c = commands[i];

            switch (c)
            {
                case 'F':
                {
                    Vector3 newPos = pos + ForwardVector(rot) * stepLength;

                    // draw branch segment
                    DrawSegment(pos, newPos);

                    // leaf at true branch tips only
                    if (enableLeaves && leafPrefab && IsLeafEndpoint(commands, i))
                    {
                        SpawnLeaf(newPos, rot);
                    }

                    pos = newPos;
                    break;
                }

                case '+':
                    rot += angleDeg;
                    break;

                case '-':
                    rot -= angleDeg;
                    break;

                case '[':
                    stack.Push(new TurtleState { position = pos, rotation = rot });
                    break;

                case ']':
                    if (stack.Count > 0)
                    {
                        var state = stack.Pop();
                        pos = state.position;
                        rot = state.rotation;
                    }
                    break;

                default:
                    
                    break;
            }
        }
    }

    Vector3 ForwardVector(float angleDeg)
    {
        float rad = angleDeg * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
    }

    void DrawSegment(Vector3 start, Vector3 end)
    {
        var lr = Instantiate(linePrefab, lineParent ? lineParent : transform);
        lr.positionCount = 2;
        lr.useWorldSpace = true;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        _spawnedLines.Add(lr);

        IncludePointInBounds(start);
        IncludePointInBounds(end);
    }

    void IncludePointInBounds(Vector3 p)
    {
        if (!HasBounds)
        {
            HasBounds = true;
            LastBounds = new Bounds(p, Vector3.zero);
        }
        else
        {
            LastBounds.Encapsulate(p);
        }
    }

     
    bool IsLeafEndpoint(string commands, int i)
    {
        for (int j = i + 1; j < commands.Length; j++)
        {
            char c = commands[j];

            if (c == 'F')
                return false;  

            if (c == ']')
                return true;   
        }

         
        return true;
    }

    void SpawnLeaf(Vector3 position, float rotationDeg)
    {
        var parent = leafParent ? leafParent : transform;

        var leaf = Instantiate(leafPrefab, parent);
        leaf.transform.position = position;
        leaf.transform.rotation = Quaternion.Euler(0f, 0f, rotationDeg - 90f);

        _spawnedLeaves.Add(leaf);

        IncludePointInBounds(position);
    }
}
