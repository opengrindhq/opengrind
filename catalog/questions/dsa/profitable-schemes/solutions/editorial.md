## Try every set of crimes

With `k` crimes there are 2^k sets. For each set, add up the members it needs and the profit it earns. Count the set if the members fit in `n` and the profit reaches `min_profit`. This is always right, but with 100 crimes it is hopeless: O(2^k · k) time.

## Count sets by members used and capped profit

Build a table `ways[j][k]`: the number of sets that use at most `j` members and earn at least `k` profit. Profit above `min_profit` counts the same as reaching it, so `k` only goes up to `min_profit`. The empty set counts in every row with `k = 0`, so start there.

To add a crime that needs `g` members and earns `p`, every set that already exists can either stay as it is, or take the crime. A set that takes the crime uses `g` more members, and it needs `k - p` profit from the rest, which is at least 0. So for each `j` and `k`, add `ways[j - g][max(0, k - p)]` to `ways[j][k]`. Going down through `j` makes sure each crime is added only to sets that were there before it.

Walk through `n = 4`, `min_profit = 2`, crimes `(group 1, profit 2)` and `(group 3, profit 1)`:

- Start: `ways[j][0] = 1` for every `j`. Every other entry is 0.
- Add the first crime. Rows `j >= 1` gain the set `{first}`, so `ways[j]` becomes `[2, 1, 1]`.
- Add the second crime. Only rows `j = 3` and `j = 4` can take it, from rows 0 and 1. Row 4 becomes `[4, 3, 2]`.
- The answer is `ways[4][2]`, which is 2: the set `{first}` and the set of both crimes.

The table has `c * n * min_profit` steps: O(c · n · min_profit) time and O(n · min_profit) space.
