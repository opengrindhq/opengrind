You are given a list of coin denominations, `coins`, all different and in any order. You have as many of each as you like. Return how many combinations of coins add up to exactly `target` and obey the gap rule.

**The gap rule:** any two different denominations in the same combination must differ by at least `gap`. Several coins of the same denomination are always allowed.

A combination is set by how many coins of each denomination it uses. The order of the coins doesn't matter.

- If no combination works, return `0`.
- The count can be very large, so return it modulo `1000000007`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= coins.length <= 100`
- `1 <= coins[i] <= 1000`, all different
- `1 <= target <= 1000`
- `1 <= gap <= 1000`
