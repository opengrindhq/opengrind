## Two states per index

At every index `i`, we have two options: either leave `nums1[i]` and `nums2[i]` as they are, or swap them. Whether a choice keeps both prefixes strictly increasing depends only on the choice made at index `i - 1`.

We maintain two values as we scan through the lists:
- `no_swap`: the minimum swaps needed for the prefix up to index `i` if elements at `i` are not swapped.
- `swap`: the minimum swaps needed for the prefix up to index `i` if elements at `i` are swapped.

At index 0, base cases are `no_swap = 0` and `swap = 1`.

For each index `i` from 1 to `n - 1`, we evaluate two compatibility conditions:

1. **Direct order (`nums1[i - 1] < nums1[i]` and `nums2[i - 1] < nums2[i]`):**
   Maintaining the same swap status between `i - 1` and `i` keeps both sequences increasing. We can transition from `prev_no_swap` to `no_swap`, and from `prev_swap` to `swap + 1`.

2. **Cross order (`nums1[i - 1] < nums2[i]` and `nums2[i - 1] < nums1[i]`):**
   Inverting the swap status between `i - 1` and `i` keeps both sequences increasing. We can transition from `prev_swap` to `no_swap`, and from `prev_no_swap` to `swap + 1`.

Both conditions can be satisfied simultaneously, in which case we take the minimum of the possible transitions.

### Walkthrough

Consider `nums1 = [1, 5, 3, 7]` and `nums2 = [2, 2, 6, 8]`:

- **Index 0:** `no_swap = 0`, `swap = 1`.
- **Index 1 (pair `5` and `2`, previous pair `1` and `2`):** Direct order fails (`2 < 2` is false). Cross order holds (`1 < 2` and `2 < 5`). So `no_swap = prev_swap = 1` and `swap = prev_no_swap + 1 = 1`.
- **Index 2 (pair `3` and `6`, previous pair `5` and `2`):** Direct order fails (`5 < 3` is false). Cross order holds (`5 < 6` and `2 < 3`). So `no_swap = prev_swap = 1` and `swap = prev_no_swap + 1 = 2`.
- **Index 3 (pair `7` and `8`, previous pair `3` and `6`):** Both orders hold (`3 < 7`, `6 < 8`, `3 < 8`, `6 < 7`). So `no_swap = min(1, 2) = 1` and `swap = min(2 + 1, 1 + 1) = 2`.

The answer is `min(1, 2) = 1`: swap only at index 1.

### Complexity

- **Time:** `O(n)`, performing a single linear pass of constant-time transitions.
- **Space:** `O(1)`, storing only the states for the previous and current index.
