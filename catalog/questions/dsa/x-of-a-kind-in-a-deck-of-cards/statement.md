You are given a deck of cards as a list. Card `i` shows the number `deck[i]`. The cards can be in any order, and numbers can repeat.

Split all the cards into one or more groups so that:

- every group has the same number of cards, and that number is at least 2
- all the cards in a group show the same number

Two groups may show the same number.

<figure data-figure="question"></figure>

Return `true` if the cards can be split this way, or `false` if they can't.

## Constraints

- `1 <= deck.length <= 10^4`
- `0 <= deck[i] < 10^4`
