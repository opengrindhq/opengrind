Alice and Bob play a game on a string `num` of even length. The string holds digits and `?` characters.

Alice moves first, and then they take turns. On a turn, a player picks a `?` and replaces it with any digit from 0 to 9. The game ends when no `?` is left.

At the end, the first half of `num` and the second half are each summed. Bob wins when the two sums are equal. Alice wins when they differ.

Assume both players play as well as they can. Return `true` if Alice wins, and `false` if Bob wins.

## Constraints

- `2 <= num.length <= 10^5`
- `num.length` is even.
- `num` contains only digits and `?`.
