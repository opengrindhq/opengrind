A player stands before several stacks of coins. Each stack is given as a list of coin values, from the top coin down to the bottom coin. The player may take only the top coin of a stack. Once it is taken, the coin beneath it becomes that stack's top.

The player takes exactly `k` coins altogether, from any stacks, in any order. Return the largest total value the player can hold after taking `k` coins.

## Constraints

- `1 <= piles.length <= 1000`
- `1 <= piles[i].length`
- `1 <= piles[i][j] <= 10^5`
- `1 <= k <= sum(piles[i].length) <= 2000`
