You are given the resistance levels of a row of buildings, `resistance[0]` through `resistance[n - 1]`, listed in the order a visitor reaches them.

For each building `i`, add up the resistance of every earlier building `j < i` whose resistance is strictly less than `resistance[i]`. Equal resistances do not count. Take each sum modulo 1000000007.

Return the list of these sums, one per building, in the same order. The first building has nothing before it, so its sum is 0.

## Constraints

- `1 <= resistance.length <= 100000`
- `0 <= resistance[i] <= 1000000000`
