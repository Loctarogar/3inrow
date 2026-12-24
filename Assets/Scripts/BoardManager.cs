using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private GameObject crystalPrefab;
    [SerializeField] private Transform crystalBoard;
    [SerializeField] private float crystalSpacingX = 1f;
    [SerializeField] private float crystalSpacingY = 1.15f;
    [SerializeField] private RuntimeAnimatorController redCrystalController;
    [SerializeField] private RuntimeAnimatorController greenCrystalController;
    [SerializeField] private RuntimeAnimatorController yellowCrystalController;
    [SerializeField] private RuntimeAnimatorController unicolorCrystalController;
    [SerializeField] private RuntimeAnimatorController blueCrystalController;
    [SerializeField] private RuntimeAnimatorController purpleCrystalController;
    [SerializeField] private Sprite redCrystal;
    [SerializeField] private Sprite blueCrystal;
    [SerializeField] private Sprite greenCrystal;
    [SerializeField] private Sprite yellowCrystal;
    [SerializeField] private Sprite purpleCrystal;
    [SerializeField] private Sprite universalCrystal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public const int Width = 7;
    public const int Height = 7;

    public enum CrystalType
    {
        Red,
        Blue,
        Green,
        Yellow,
        Purple,
        Universal,
        Empty
    }

    private CrystalType[,] board = new CrystalType[Width, Height];
    private Crystal[,] crystals = new Crystal[Width, Height];
    
    private HashSet<Vector2Int> matchedPositions = new HashSet<Vector2Int>();

    private Crystal selectedCrystal;

    private int comboLevel = 0;
    private List<Vector2Int> currentMatch = new List<Vector2Int>();
    private int currentMatchPoints;
    private int redMatchCount;
    private int blueMatchCount;
    private int greenMatchCount;
    void Start()
    {
        CreateBoard();
    }
    private Crystal CreateCrystal(int x, int y, CrystalType type)
    {
        GameObject crystalObject = Instantiate(
            crystalPrefab,
            crystalBoard
            );

        crystalObject.transform.localPosition = new Vector3(
            x - (Width - 1) / 2f * crystalSpacingX,
            (y - (Height - 1) / 2f) * crystalSpacingY,
            0
        );

        crystalObject.transform.localScale = new Vector3(0.3f, 0.3f, 1f);

        SpriteRenderer renderer = crystalObject.GetComponent<SpriteRenderer>();

        renderer.sprite = GetCrystalSprite(type);

        Crystal crystal = crystalObject.GetComponent<Crystal>();

        if (crystal == null)
        {
            Destroy(crystalObject );

            return null;
        }

        crystal.Initialize(x, y, this);

        switch (type) 
        {
            case CrystalType.Red:
                crystal.PlayRedIdleAnimation(redCrystalController);
                break;

            case CrystalType.Green:
                crystal.PlayGreenIdleAnimation(greenCrystalController);
                break;

            case CrystalType.Yellow:
                crystal.PlayYellowIdleAnimation(yellowCrystalController);
                break;

            case CrystalType.Blue:
                crystal.PlayBlueIdleAnimation(blueCrystalController);
                break;

            case CrystalType.Purple:
                crystal.PlayPurpleIdleAnimation(purpleCrystalController);
                break;

            case CrystalType.Universal:
                crystal.PlayUnicolorIdleAnimation(unicolorCrystalController);
                break;
        }

        board[x, y] = type;
        crystals[x, y] = crystal;

        return crystal;
    }

    private void CreateBoard()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                CrystalType type = GetRandomCrystalType(x, y);

                CreateCrystal(x, y, type);
            }
        }
    }


    private CrystalType GetRandomCrystalType(int x, int y)
    {
        List<CrystalType> availableTypes = new List<CrystalType>
    {
        CrystalType.Red,
        CrystalType.Blue,
        CrystalType.Green,
        CrystalType.Yellow,
        CrystalType.Purple,
        CrystalType.Universal
    };

        if (x >= 2 && board[x - 1, y] == board[x - 2, y])
        {
            availableTypes.Remove(board[x - 1, y]);
        }

        if (y >= 2 && board[x, y - 1] == board[x, y - 2])
        {
            availableTypes.Remove(board[x, y - 1]);
        }
        CrystalType crystalNumber =
        availableTypes[Random.Range(0, availableTypes.Count)];

        if (crystalNumber == CrystalType.Universal)
        {
            CrystalType crystalNumber2 =
                availableTypes[Random.Range(0, availableTypes.Count)];

            if (crystalNumber2 != CrystalType.Universal)
                crystalNumber = crystalNumber2;
        }

        return crystalNumber;
    }

    private Sprite GetCrystalSprite(CrystalType type)
    {
        switch (type)
        {
            case CrystalType.Red:
                return redCrystal;

            case CrystalType.Blue:
                return blueCrystal;

            case CrystalType.Green:
                return greenCrystal;

            case CrystalType.Yellow:
                return yellowCrystal;

            case CrystalType.Purple:
                return purpleCrystal;

            case CrystalType.Universal: 
                return universalCrystal;

            default:
                return redCrystal;
        }
    }


    public void SelectCrystal(Crystal crystal)
    {
        if (selectedCrystal == null)
        {
            selectedCrystal = crystal;
            return;
        }

        if (selectedCrystal == crystal)
        {
            selectedCrystal = null;
            return;
        }

        int distanceX = Mathf.Abs(selectedCrystal.X - crystal.X);
        int distanceY = Mathf.Abs(selectedCrystal.Y - crystal.Y);

        if (distanceX + distanceY == 1)
        {
            StartCoroutine(SwapCrystals(selectedCrystal, crystal));
        }

        selectedCrystal = null;
    }


    public void SwapByDirection(Crystal source, Vector2Int direction)
    {
        selectedCrystal = null;

        if (source == null)
        {
            return;
        }

        int targetX = source.X + direction.x;
        int targetY = source.Y + direction.y;

        if (targetX < 0 || targetX >= Width ||
            targetY < 0 || targetY >= Height)
        {
            return;
        }

        Crystal target = crystals[targetX, targetY];

        if (target == null)
        {
            return;
        }

        StartCoroutine(SwapCrystals(source, target));
    }

    private IEnumerator SwapCrystals(Crystal first, Crystal second)
    {
        int firstX = first.X;
        int firstY = first.Y;
        int secondX = second.X;
        int secondY = second.Y;

        // Zamiana typów kryształów na planszy.
        CrystalType tempType = board[firstX, firstY];
        board[firstX, firstY] = board[secondX, secondY];
        board[secondX, secondY] = tempType;

        // Zamiana referencji do obiektów kryształów.
        Crystal tempCrystal = crystals[firstX, firstY];
        crystals[firstX, firstY] = crystals[secondX, secondY];
        crystals[secondX, secondY] = tempCrystal;

        // Zamiana pozycji graficznych.
        Vector3 firstPosition = first.transform.position;
        first.transform.position = second.transform.position;
        second.transform.position = firstPosition;

        // Aktualizacja współrzędnych kryształów.
        first.Initialize(secondX, secondY, this);
        second.Initialize(firstX, firstY, this);

        //Debug.Log("Kryształy zamieniły się miejscami");

        yield return new WaitForSeconds(0.5f);

        matchedPositions.Clear();

        // Sprawdzamy obie kliknięte figury w nowych pozycjach.

        bool firstMatch = FindAllMatchesAt(firstX, firstY);
        bool secondMatch = FindAllMatchesAt(secondX, secondY);

        if (!firstMatch && !secondMatch)
        {
            // Brak dopasowania: cofamy zamianę.
            tempType = board[firstX, firstY];
            board[firstX, firstY] = board[secondX, secondY];
            board[secondX, secondY] = tempType;

            tempCrystal = crystals[firstX, firstY];
            crystals[firstX, firstY] = crystals[secondX, secondY];
            crystals[secondX, secondY] = tempCrystal;

            firstPosition = first.transform.position;
            first.transform.position = second.transform.position;
            second.transform.position = firstPosition;

            first.Initialize(firstX, firstY, this);
            second.Initialize(secondX, secondY, this);

            matchedPositions.Clear();

            //Debug.Log("Brak dopasowania. Cofnięto zamianę.");
            yield break;
        }

        comboLevel = 1;
        redMatchCount = 0;
        blueMatchCount = 0;
        greenMatchCount = 0;

        // Szukamy połączonych dopasowań, w tym T i L.
        ExpandMatches();
        CountMatchedCrystals();
        // Usuwamy zapisane kryształy.
        foreach (Vector2Int position in matchedPositions)
        {
            Crystal crystal = crystals[position.x, position.y];

            if (crystal != null)
            {
                Destroy(crystal.gameObject);
            }

            crystals[position.x, position.y] = null;
            board[position.x, position.y] = CrystalType.Empty;
        }

        matchedPositions.Clear();

        while (true)
        {
            DropCrystals();
            FillEmptySpaces();

            yield return new WaitForSeconds(0.3f);

            matchedPositions.Clear();

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    FindMatchesAt(x, y, true);
                    FindMatchesAt(x, y, false);
                }
            }

            if (matchedPositions.Count == 0) 
            {
                //Debug.Log("Combo zakończone");
                comboLevel = 0;
                break;
            }

            comboLevel++;

            CountMatchedCrystals();
            ExpandMatches();

            foreach (Vector2Int position in matchedPositions) 
            {
                Crystal crystal = crystals[position.x, position.y];

                if(crystal != null)
                {  
                    Destroy(crystal.gameObject); 
                }

                crystals[position.x, position.y] = null;
                board[position.x, position.y] = CrystalType.Empty;
            }

            matchedPositions.Clear();
        }

        GameManager.EndHeroTurn();
    }
    private void CountMatchedCrystals()
    {
        foreach (Vector2Int position in matchedPositions)
        {
            switch (board[position.x, position.y])
            {
                case CrystalType.Red:
                    redMatchCount++;
                    break;

                case CrystalType.Blue:
                    blueMatchCount++;
                    break;

                case CrystalType.Green:
                    greenMatchCount++;
                    break;
            }
        }
    }
    private int CalculateRedDamage()
    {
        if (redMatchCount >= 7) return 12;
        if (redMatchCount == 6) return 10;
        if (redMatchCount == 5) return 8;
        if (redMatchCount == 4) return 7;
        if (redMatchCount == 3) return 5;

        return 0;
    }
    private int CalculateBlueHealing()
    {
        if (blueMatchCount >= 7) return 10;
        if (blueMatchCount == 6) return 8;
        if (blueMatchCount == 5) return 7;
        if (blueMatchCount == 4) return 5;
        if (blueMatchCount == 3) return 3;

        return 0;
    }
    private int CalculateGreenProtection()
    {
        if (greenMatchCount >= 5) return 2;
        if (greenMatchCount >= 3) return 1;

        return 0;
    }

    private bool FindMatchesAt(int x, int y, bool horizontal)
    {
        CrystalType type = board[x, y];

        if (type == CrystalType.Empty)
        {
            return false;
        }

        int count = 1;

        int limit = horizontal ? Width : Height;
        int start = horizontal ? x : y;

        for (int i = start - 1; i >= 0; i--)
        {
            int checkX = horizontal ? i : x;
            int checkY = horizontal ? y : i;

            if (board[checkX, checkY] != type && board[checkX, checkY] != CrystalType.Universal)
                break;

            count++;
        }

        for (int i = start + 1; i < limit; i++)
        {
            int checkX = horizontal ? i : x;
            int checkY = horizontal ? y : i;

            if (board[checkX, checkY] != type && board[checkX, checkY] != CrystalType.Universal)
                break;

            count++;
        }

        if (count < 3)
            return false;

        int min = start;
        int max = start;

        while (min > 0)
        {
            int checkX = horizontal ? min - 1 : x;
            int checkY = horizontal ? y : min - 1;

            if (board[checkX, checkY] != type && board[checkX, checkY] != CrystalType.Universal)
                break;

            min--;
        }

        while (max < limit - 1)
        {
            int checkX = horizontal ? max + 1 : x;
            int checkY = horizontal ? y : max + 1;

            if (board[checkX, checkY] != type && board[checkX, checkY] != CrystalType.Universal)
                break;

            max++;
        }

        for (int i = min; i <= max; i++)
        {
            int matchX = horizontal ? i : x;
            int matchY = horizontal ? y : i;

            matchedPositions.Add(new Vector2Int(matchX, matchY));
        }

        return true;
    }

    private bool FindAllMatchesAt(int x, int y)
    {
        bool horizontalMatch = FindMatchesAt(x, y, true);
        bool verticalMatch = FindMatchesAt(x, y, false);

        return horizontalMatch || verticalMatch;
    }

    private void ExpandMatches()
    {
        HashSet<Vector2Int> checkedPositions = new HashSet<Vector2Int>();
        Queue<Vector2Int> positionsToCheck = new Queue<Vector2Int>();

        foreach (Vector2Int position in matchedPositions)
        {
            positionsToCheck.Enqueue(position);
        }

        while (positionsToCheck.Count > 0)
        {
            Vector2Int position = positionsToCheck.Dequeue();

            if (!checkedPositions.Add(position))
            {
                continue;
            }

            int previousCount = matchedPositions.Count;

            FindMatchesAt(position.x, position.y, true);
            FindMatchesAt(position.x, position.y, false);

            if (matchedPositions.Count > previousCount)
            {
                foreach (Vector2Int newPosition in matchedPositions)
                {
                    if (!checkedPositions.Contains(newPosition))
                    {
                        positionsToCheck.Enqueue(newPosition);
                    }
                }
            }
        }
    }

    private void DropCrystals()
    {
        for (int x = 0; x < Width; x++)
        {
            int targetY = 0;

            for (int y = 0; y < Height; y++)
            {
                if (board[x, y] == CrystalType.Empty)
                    continue;

                if (targetY != y)
                {
                    CrystalType type = board[x, y];
                    Crystal crystal = crystals[x, y];

                    board[x, targetY] = type;
                    crystals[x, targetY] = crystal;

                    board[x, y] = CrystalType.Empty;
                    crystals[x, y] = null;

                    crystal.transform.localPosition = new Vector3(
                        (x - (Width - 1) / 2f) * crystalSpacingX,
                        (targetY - (Height - 1) / 2f) * crystalSpacingY,
                        0
                    );

                    crystal.Initialize(x, targetY, this);
                }

                targetY++;
            }
        }

        //Debug.Log("Kryształy spadły na niższe pola.");
    }

    private void FillEmptySpaces()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (board[x, y] != CrystalType.Empty)
                    continue;

                CrystalType type = GetRandomCrystalType(x, y);
                CreateCrystal(x, y, type);
            }
        }

    }

    public void FindBestMatchOnBoard()
    {
        currentMatch.Clear();
        currentMatchPoints = 0;

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                CrystalType type = board[x, y];

                if (type == CrystalType.Empty ||
                    type == CrystalType.Universal)
                    continue;

                // Para pozioma
                if (x + 1 < Width && board[x + 1, y] == type)
                {
                    CheckWarlordMove(
                        new Vector2Int(x, y),
                        new Vector2Int(x + 1, y),
                        type,
                        true
                    );
                }

                // Para pionowa
                if (y + 1 < Height && board[x, y + 1] == type)
                {
                    CheckWarlordMove(
                        new Vector2Int(x, y),
                        new Vector2Int(x, y + 1),
                        type,
                        false
                    );
                }
            }
        }
    }

    private void CheckWarlordMove(
        Vector2Int first,
        Vector2Int second,
        CrystalType type,
        bool horizontal)
    {
        Vector2Int direction = horizontal
            ? Vector2Int.right
            : Vector2Int.up;

        Vector2Int perpendicular = horizontal
            ? Vector2Int.up
            : Vector2Int.right;

        Vector2Int[] targets =
        {
        first - direction,
        second + direction
    };

        foreach (Vector2Int target in targets)
        {
            Vector2Int[] sources =
            {
            target + perpendicular,
            target - perpendicular
        };

            foreach (Vector2Int source in sources)
            {
                if (!IsInsideBoard(source) || !IsInsideBoard(target))
                    continue;

                if (board[source.x, source.y] != type)
                    continue;

                currentMatch.Clear();
                currentMatch.Add(source);
                currentMatch.Add(target);
                currentMatch.Add(first);
                currentMatch.Add(second);

                currentMatchPoints = 3;
            }
        }
    }

    private bool IsInsideBoard(Vector2Int position)
    {
        return position.x >= 0 && position.x < Width &&
               position.y >= 0 && position.y < Height;
    }
    public IEnumerator WarlordMove()
    {
        FindBestMatchOnBoard();

        if (currentMatch.Count != 4)
        {
            GameManager.EndWarlordTurn();
            yield break;
        }

        Vector2Int source = currentMatch[0];
        Vector2Int target = currentMatch[1];

        Crystal first = crystals[source.x, source.y];
        Crystal second = crystals[target.x, target.y];

        // Zamiana typów
        CrystalType tempType = board[source.x, source.y];
        board[source.x, source.y] = board[target.x, target.y];
        board[target.x, target.y] = tempType;

        // Zamiana referencji
        crystals[source.x, source.y] = second;
        crystals[target.x, target.y] = first;

        // Zamiana pozycji
        Vector3 tempPosition = first.transform.position;
        first.transform.position = second.transform.position;
        second.transform.position = tempPosition;

        first.Initialize(target.x, target.y, this);
        second.Initialize(source.x, source.y, this);

        yield return new WaitForSeconds(0.5f);

        matchedPositions.Clear();

        FindAllMatchesAt(target.x, target.y);
        ExpandMatches();

        foreach (Vector2Int position in matchedPositions)
        {
            Crystal crystal = crystals[position.x, position.y];

            if (crystal != null)
                Destroy(crystal.gameObject);

            crystals[position.x, position.y] = null;
            board[position.x, position.y] = CrystalType.Empty;
        }

        matchedPositions.Clear();
        currentMatch.Clear();

        yield return new WaitForSeconds(0.3f);

        DropCrystals();
        FillEmptySpaces();

        yield return new WaitForSeconds(0.3f);

        GameManager.EndWarlordTurn();
    }

    void Update()
    {
        
    }
}

/* 
 1.wygenerować kryształy na planszy tak żeby nie było dopasowań -> CreateBoard() 
 2 start tury -> ?
 3.pobrać koordynaty wybranego graczem/generałem kryształa po jego przystawieniu -> ?
 4.dla wybranego kryształa sprawdzić czy są dopasowania -> ?
   jeżeli nie ma dopasowań to wrócić kryształy na miejsca -> ?
 5.jeżeli są dopasowania, uruchomić licznik dopasowanych kryształów -> ?
 6.dodać ilość krystałów do licznika -> ?
 7.usunąć dopasowane kryształy -> ?
 8.sprawdzić całą płanszę (każdy kryształ od lewego z góry) czy są inne dopasowanias  -> ?
 9.usuwać dopasowania na bieżąco dodająć ilości usuniętych kryształów do licznika kryształów -> ?
 10.uruchomić mechanizm opadania kryształów -> ?
 11.uruchomić mechanizm dodania brakujących kryształów -> ?
 12.powtarzać punkty 7-11 aż nie zostanie dopasowań -> ?
 13.naliczyć graczowi/generałowi punkty dopasowanych kryształów -> ?
 14.koniec tury -> ?
 */
