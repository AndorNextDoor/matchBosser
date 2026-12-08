using UnityEngine;

public class InputManager : MonoBehaviour
{
    [SerializeField] private LayerMask gemLayer;
    private Gem gem;
    private Vector2 gemStartingPos;
    [SerializeField] private float gemMaxBoundaries = 0.7f;

    [SerializeField] private BoardManager boardManager;
    private BoardResolver boardresolver;

    private void Awake()
    {
        boardManager = GetComponent<BoardManager>();
        boardresolver = GetComponent<BoardResolver>();
    }

    void Update()
    {
        if (boardresolver.IsResolving)
            return;

        //RETURN AND MAKE STATES LATER
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit;

            hit = Physics2D.Raycast(new Vector2(ray.origin.x, ray.origin.y), new Vector2(ray.direction.x, ray.direction.y), 100, gemLayer);

            if (hit.transform == null)
                return;

            if (hit.transform.TryGetComponent<Gem>(out Gem foundGem))
            {
                gem = foundGem;
                gemStartingPos = gem.transform.position;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (gem == null)
                return;

            gem.transform.position = gemStartingPos;

            gem = null;
        }

        ChangeGemPosition();
    }

    private void ChangeGemPosition()
    {
        if (gem == null)
            return;

        //IDK how to do this just testing

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    
        float absX = Mathf.Abs(mousePos.x - gemStartingPos.x);
        float absY = Mathf.Abs(mousePos.y - gemStartingPos.y);

        Vector2 newPos;
        
        if(absX > absY)
        {
            newPos.x = mousePos.x;
            newPos.y = gemStartingPos.y;
        }
        else
        {
            newPos.x = gemStartingPos.x;
            newPos.y = mousePos.y;
        }

        gem.transform.position = newPos;

        CheckBoundaries(absX, absY, mousePos);
    }

    private void CheckBoundaries(float absX, float absY, Vector3 mousePos)
    {
        if (absX > gemMaxBoundaries || absY > gemMaxBoundaries)
        {
            bool swapPassed = false;
            if (absX > absY)
            {
                if (mousePos.x - gemStartingPos.x > 0)
                {
                    swapPassed = boardManager.SwapMatches(gem, gem.x + 1, gem.y);
                }
                else
                {
                    swapPassed = boardManager.SwapMatches(gem, gem.x - 1, gem.y);
                }
            }
            else
            {
                if (mousePos.y - gemStartingPos.y > 0)
                {
                    swapPassed = boardManager.SwapMatches(gem, gem.x, gem.y + 1);
                }
                else
                {
                    swapPassed = boardManager.SwapMatches(gem, gem.x, gem.y - 1);
                }
            }

            if (!swapPassed)
            {
                gem.transform.position = gemStartingPos;
            }

            gem = null;
            return;
        }
    }
}
