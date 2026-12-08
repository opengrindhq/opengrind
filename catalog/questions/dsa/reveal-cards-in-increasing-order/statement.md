You are given a list `deck` of whole numbers, all different from each other. The list gives the cards of a deck, and you may arrange the cards in any order you like before you start.

All the cards start face down. Reveal them with this routine, repeated until every card is face up:

- Take the top card, turn it face up, and remove it from the deck.
- If any cards are still in the deck, move the new top card to the bottom of the deck.

Return an arrangement of the cards, listed from top to bottom, so that the cards are revealed in increasing order.

## Constraints

- `1 <= deck.length <= 1000`
- `1 <= deck[i] <= 10^6`
- All the values in `deck` are unique.
