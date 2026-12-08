## Best chain length for each value

A chain is a subsequence where each element is `difference` more than the one before. Take any element `x` in the array. The best chain that ends at `x` is one longer than the best chain that ends at `x - difference`, if that value appeared earlier in the array. If it didn't, `x` starts a new chain of length 1.

So scan the array left to right and keep a table from each value to the longest chain that ends at it. For each element `x`:

1. Look up `x - difference` in the table. Use 0 if it is missing.
2. Add 1. That is the length of the best chain ending at `x`.
3. Store it for `x`, keeping the larger of the old and new values if `x` repeats.
4. Track the largest length seen.

Take `arr = [4, 6, 1, 8, 10]` with `difference = 2`:

| Element | Look up (x - 2) | Chain length | Largest so far |
|---|---|---|---|
| 4 | 2 is missing: 0 | 1 | 1 |
| 6 | 4 has 1 | 2 | 2 |
| 1 | -1 is missing: 0 | 1 | 2 |
| 8 | 6 has 2 | 3 | 3 |
| 10 | 8 has 3 | 4 | 4 |

The answer is 4, from the chain 4, 6, 8, 10.

Each element needs one table lookup and one store, so the scan takes O(n) time, with O(n) space for the table.

The direct method compares each element with every earlier element. That is O(n) comparisons for each of n elements, so O(n^2) time. It is correct but too slow for 100,000 elements.
