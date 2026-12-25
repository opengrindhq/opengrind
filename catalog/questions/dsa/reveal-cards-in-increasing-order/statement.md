You are given the cards of a deck as a list of positive integers, `deck`. All the cards are different. Before you start, you may put them in any order you like.

The deck then lies face down, and this turn repeats until every card is face up:

1. Turn the top card face up and take it out of the deck.
2. If any cards are left, move the card that is now on top to the bottom.

Return the order to put the cards in, listed from top to bottom, so that they are turned up from smallest to largest. There is always exactly one such order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= deck.length <= 1000`
- `1 <= deck[i] <= 10^6`
- All the values in `deck` are different.
