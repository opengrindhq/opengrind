Alice and Bob play a game on a string `num` of even length. The string holds digits and `?` characters.

Alice moves first, and then they take turns. On a turn, a player picks any `?` that is left, in either half, and replaces it with a digit from 0 to 9. The game ends when no `?` is left. If there is none at the start, no one moves.

At the end, the digits of the first half of `num` are summed, and so are the digits of the second half. Bob wins when the two sums are equal. Alice wins when they differ.

Assume both players play as well as they can. Return `true` if Alice wins, and `false` if Bob wins.

<figure data-figure="question"></figure>

## Constraints

- `2 <= num.length <= 10^5`
- `num.length` is even.
- `num` contains only digits and `?`.
