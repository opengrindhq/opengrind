You have four cards, and each one shows a whole number from 1 to 9. Two cards may show the same number.

Build an expression that uses every card exactly once, in any order. You may use the operators `+`, `-`, `*` and `/`, each as often as you like, and parentheses.

Each operation combines exactly two values, so a minus sign can't stand in front of a number on its own. Division keeps the fraction, so `1 / 4` is `0.25`. Two cards can't be joined into one number: the cards `1` and `2` can't make `12`.

Return `true` if some such expression equals exactly 24, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `cards.length == 4`
- `1 <= cards[i] <= 9`
