You have a word `s` made of lowercase letters, plus a sequence of moves. Each move is a pair `[direction, amount]`. A direction of `0` slides every letter toward the front by `amount` places, and a direction of `1` slides them toward the back by `amount` places. Letters that fall off one side reappear on the other side.

Carry out the moves one after another, then report the word that remains.

## Constraints

- `1 <= len(s) <= 100000`
- `s` contains only lowercase English letters
- `1 <= shifts.length <= 100000`
- Each operation is `[direction, amount]`, where `direction` is `0` or `1`
- `0 <= amount <= 10^9`
