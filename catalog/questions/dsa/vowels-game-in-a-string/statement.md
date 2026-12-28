Alice and Bob play a game on a string `s` of lowercase letters. They take turns, and Alice moves first.

On a turn, a player deletes one piece of the string. A piece is one or more neighbouring letters. The letters on either side of it then close up.

- Alice's piece must hold an odd number of vowels.
- Bob's piece must hold an even number of vowels. Zero is even, so he may delete a piece with no vowels.

The vowels are `a`, `e`, `i`, `o` and `u`.

<figure data-figure="question"></figure>

A player who can't delete anything on their turn loses. Both players choose their moves as well as possible.

Return `true` if Alice wins, and `false` if Bob wins.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of lowercase English letters
