You are given an array `cards`, where `cards[i]` is the value printed on card `i`.

You pick up a run of cards that sit next to each other, from some card `i` to some card `j`, both included. The pick counts only if two of the cards in it have the same value.

Return the number of cards in the shortest run that holds two cards of equal value. If no run can do that, return `-1`.

## Constraints

- `1 <= cards.length <= 10^5`
- `0 <= cards[i] <= 10^6`
