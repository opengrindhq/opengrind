You have coins with the distinct values in `coins`, and an unlimited supply of each. You may not combine coins of different values. So an amount can be made only if it is a positive multiple of some coin's value.

<figure data-figure="question"></figure>

List every amount you can make in increasing order. An amount that several coins can make is listed once. Return the amount at position `k`, counting from 1.

`coins` can be in any order. The answer can be larger than a 32-bit integer holds.

## Constraints

- `1 <= coins.length <= 15`
- `1 <= coins[i] <= 25`
- `1 <= k <= 2 * 10^9`
- The values in `coins` are all different.
