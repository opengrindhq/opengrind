## Compare every pair

Check every two positions `i` and `j` with `i` different from `j`, and count the ones where `arr[i]` is the negative of `arr[j]`. Each pair only needs checking once. For 100,000 values that is about 5 billion pairs, so this is O(n^2) time and O(1) space. It is correct, just too slow at the limit.

## Count each value's partners

A copy of a value pairs with every copy of its negative, and with nothing else. So positions don't matter, only how many copies of each value there are.

Count how often each value appears. Then, for each positive value `v`, multiply its count by the count of `-v` and add the product to the total. Negative values are skipped: every pair has exactly one positive side, so looking at the positive side counts each pair once.

Walk through `[4, -4, 2, -2, -4, 4]`:

| Positive value | Copies of it | Copies of its negative | Pairs |
|---|---|---|---|
| 4 | 2 | 2 | 4 |
| 2 | 1 | 1 | 1 |

Total: 5. Counting the values takes one pass, and the lookups take one step per distinct value, so this is O(n) time and O(n) space.
