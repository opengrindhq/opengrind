## Try every subset

A subsequence is any choice of positions, kept in their order. With n values there are 2 to the power of n subsets, one of them empty. Multiply the values in each one and count those at most p. This is correct, but it takes O(2^n * n) time, so it can never finish at 1000 values. Space is O(n) for the current subset.

## Count ways per product value

Every value is at least 1, so a product only grows as numbers join it. Any product above p can be dropped for good. Keep `ways[v]`, the number of subsequences seen so far with product v, for each v from 1 to p. Start with `ways[1] = 1` for the empty subsequence.

When a number x arrives, every old subsequence with product v can grow to product v times x, if that is at most p. So `ways[v * x]` gains `ways[v]`. Work from the top of the table down, so each old count is read before this number changes it. That way the number is used at most once per subsequence.

At the end, add up all the entries and subtract 1 for the empty subsequence, then reduce modulo `10^9 + 7`. This takes O(n * p) time and O(p) space, about a million steps at the limits.

## Walkthrough

Take example-1, with nums `[2, 3, 5]` and p `10`. These are the non-zero entries after each number, written as product: count.

| After | Entries |
|---|---|
| start | 1: 1 |
| 2 | 1: 1, 2: 1 |
| 3 | 1: 1, 2: 1, 3: 1, 6: 1 |
| 5 | 1: 1, 2: 1, 3: 1, 5: 1, 6: 1, 10: 1 |

The entries add up to 6. Subtract the empty subsequence and the answer is 5.
