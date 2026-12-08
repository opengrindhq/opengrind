Alice and Bob play a game on a string `s` of lowercase letters, with Alice moving first. They then alternate turns.

Alice's turn: she deletes one contiguous piece of the current string, at least one character long, that holds an odd number of vowels. Bob's turn: he deletes a contiguous piece, at least one character long, that holds an even number of vowels. Vowels here are `a`, `e`, `i`, `o` and `u`. Zero is even, so a piece with no vowels is a legal move for Bob.

Whoever cannot delete anything on their turn loses. Assume both players look ahead and choose their best move each time.

Return `true` if Alice wins, `false` otherwise.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of lowercase English letters
