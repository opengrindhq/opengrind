You are given an array of positive integers `matchsticks`, where each value is the length of one stick. Decide whether all the sticks can be laid out as the sides of one square.

- Every stick must be used, and each goes on exactly one side.
- Sticks can be joined end to end to make a side, but no stick may be broken.

For example, sticks of length 1, 2, 3, 3 and 3 make a square of side 3: join the 1 and the 2 for one side.

Return `true` if a square can be made, and `false` if not. Lengths may repeat, and the sticks can be used in any order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= matchsticks.length <= 15`
- `1 <= matchsticks[i] <= 10^8`
