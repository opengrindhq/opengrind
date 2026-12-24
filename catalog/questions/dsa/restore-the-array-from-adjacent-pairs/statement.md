A row of `n` different integers, `nums`, has been lost. What's left is a note of which values sat side by side.

You are given `adjacent_pairs`, a list of `n - 1` pairs `[u, v]`. Each pair means that `u` and `v` were next to each other in `nums`. The pairs come in any order, and so do the two values inside a pair.

<figure data-figure="question"></figure>

Rebuild the row and return it as a list. A row can be read from either end, so two answers fit the pairs. Return the one that starts with the smaller of its two end values.

## Constraints

- `2 <= n <= 10^5`
- `adjacent_pairs.length == n - 1`, and each pair has exactly two values
- `-10^5 <= u, v <= 10^5`
- Every value in `nums` is different
- The pairs always come from one real row
