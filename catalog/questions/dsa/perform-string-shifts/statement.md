You are given a word `s` and a list of moves, `shifts`. Each move is a pair `[direction, amount]`:

- Direction `0` is a left shift. Every letter moves `amount` places toward the front.
- Direction `1` is a right shift. Every letter moves `amount` places toward the back.

A letter that moves past one end comes back in at the other end. An amount can be `0`, and it can be larger than the length of the word.

Make the moves in order, each on the word the last one left. Return the final word.

<figure data-figure="question"></figure>

## Constraints

- `1 <= length of s <= 100000`
- `s` contains only lowercase English letters
- `1 <= length of shifts <= 100000`
- each move is `[direction, amount]`, where `direction` is `0` or `1`
- `0 <= amount <= 10^9`
