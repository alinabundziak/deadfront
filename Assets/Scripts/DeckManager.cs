using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>Колода з 6 карт: 4 у руці + 2 у черзі. Використана карта йде в кінець черги,
    /// а на її місце в руці стає перша карта з черги.</summary>
    public class DeckManager : MonoBehaviour
    {
        public const int HandSize = 4;
        public const int DeckSize = 6;

        [SerializeField] private List<CardData> deck = new List<CardData>();   // рівно 6
        [SerializeField] private bool shuffleOnStart = true;

        private readonly CardData[] hand = new CardData[HandSize];
        private readonly Queue<CardData> queue = new Queue<CardData>();

        public event Action HandChanged;
        public IEnumerable<CardData> QueueCards => queue;
        public CardData NextCard => queue.Count > 0 ? queue.Peek() : null;

        private void Awake()
        {
            if (deck.Count != DeckSize)
            {
                Debug.LogError($"{name}: колода має містити рівно {DeckSize} карт, зараз {deck.Count}.", this);
                return;
            }

            var cards = new List<CardData>(deck);
            if (shuffleOnStart) Shuffle(cards);

            for (int i = 0; i < HandSize; i++) hand[i] = cards[i];
            for (int i = HandSize; i < DeckSize; i++) queue.Enqueue(cards[i]);
        }

        public CardData GetHandCard(int index) => hand[index];

        /// <summary>Циклічна заміна: використана карта → в кінець черги, нова → у руку.</summary>
        public void UseCard(int index)
        {
            CardData used = hand[index];
            hand[index] = queue.Dequeue();
            queue.Enqueue(used);
            HandChanged?.Invoke();
        }

        private static void Shuffle(List<CardData> list)   // Fisher–Yates
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
