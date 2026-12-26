You have several piles of coins. `piles[i]` lists the values of one pile's coins, from the top coin down to the bottom one.

You may only take the coin on top of a pile. Once it is taken, the coin under it becomes the top.

<figure data-figure="question"></figure>

Take exactly `k` coins in total, from any piles and in any order. Return the largest total value the `k` coins can have.

## Constraints

- `1 <= piles.length <= 1000`
- `1 <= piles[i].length`
- `1 <= piles[i][j] <= 10^5`
- `1 <= k <= sum(piles[i].length) <= 2000`
