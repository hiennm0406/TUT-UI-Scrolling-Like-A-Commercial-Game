using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    public static MenuController instance;

    public int NumOfCardsToSpawn = 15;
    [SerializeField] private GameObject _canvasObj;
    [SerializeField] private GameObject _cardToSpawn;
    [SerializeField] private Transform _cardParentTransform;
    [SerializeField] private GridLayoutGroup _group;

    public GameObject LastCardSelected { get; set; }
    public int LastSelectedIndex { get; set; }
    [HideInInspector] public List<GameObject> Cards = new List<GameObject>();

    public bool ISMenuOpen { get; private set; }

    private bool _cardsHaveSpawned;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        _canvasObj.SetActive(false);
        SpawnCards();
    }


    private void Update()
    {
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            ToggleMenu();
        }

        if (EventSystem.current.currentSelectedGameObject == null && LastCardSelected != null)
        {
            if (UserInput.MoveInput.x > 0)
            {
                int add = CalculateXAddition(1);
                HandleNextCardSelection(add);
            }

            else if (UserInput.MoveInput.x < 0)
            {
                int add = CalculateXAddition(-1);
                HandleNextCardSelection(add);
            }

            else if (UserInput.MoveInput.y > 0)
            {
                int add = CalculateYAddition(1);
                HandleNextCardSelection(add);
            }

            else if (UserInput.MoveInput.y < 0)
            {
                int add = CalculateYAddition(-1);
                HandleNextCardSelection(add);
            }
        }
    }


    private void ToggleMenu()
    {
        if (ISMenuOpen)
        {
            _canvasObj.SetActive(false);
            ISMenuOpen = false;
        }

        else
        {
            _canvasObj.SetActive(true);
            ISMenuOpen = true;

            if (!_cardsHaveSpawned)
            {
                SpawnCards();
            }
        }
    }


    private void SpawnCards()
    {
        for (int i = 0; i < NumOfCardsToSpawn; i++)
        {
            GameObject card = Instantiate(_cardToSpawn, _cardParentTransform);
            Cards.Add(card);

            if (i == 0)
            {
                EventSystem.current.SetSelectedGameObject(card);
            }
        }

        _cardsHaveSpawned = true;
    }

    private void HandleNextCardSelection(int addition)
    {
        int newIndex = LastSelectedIndex + addition;
        if (newIndex < 0)
        {
            EventSystem.current.SetSelectedGameObject(LastCardSelected);
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(Cards[newIndex]);
        }
    }

    private int CalculateXAddition(int direction)
    {
        Vector2Int count = GridLayoutGroupHelper.Size(_group);
        if (direction > 0)
        {
            if (LastSelectedIndex % count.x == count.x - 1)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        else if (direction < 0)
        {
            if (LastSelectedIndex % count.x == 0)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }

        return 0;

    }

    private int CalculateYAddition(int direction)
    {
        if (direction > 0)
        {
            Vector2Int count = GridLayoutGroupHelper.Size(_group);
            if (LastSelectedIndex - count.x < 0)
            {
                return 0;
            }
            else
            {
                return -count.x;
            }
        }

        else if (direction < 0)
        {
            Vector2Int count = GridLayoutGroupHelper.Size(_group);
            if (LastSelectedIndex + count.x > Cards.Count)
            {
                return 0;
            }
            else
            {
                return count.x;
            }
        }

        return 0;
    }



}
