You are given distinct coin denominations, a target amount, and a gap. A combination is a multiset of coins: it uses any number of each denomination and at least one coin in total. Count the combinations whose coins add up to the target, with one extra rule: any two distinct denominations that both appear in the combination must differ by at least the gap.

Two combinations are different when some denomination is used a different number of times. Denominations a combination does not use don't matter.

Return the count modulo 1000000007.

## Constraints

- `1 <= coins.length <= 100`
- `1 <= coins[i] <= 1000`, all coins distinct
- `1 <= target <= 1000`
- `1 <= gap <= 1000`
