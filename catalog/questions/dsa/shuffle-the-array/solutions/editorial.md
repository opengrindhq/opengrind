## Walk both halves together

Think of the input as two halves: the first `n` values, and the last `n`. For each position `i` from 0 to `n - 1`, output the value at position `i` of the first half, then the value at position `i` of the second half. The second half starts at index `n`, so its values are at `n + i`.

Each value is read once and written once. Time is O(n), and the output takes O(n) space.

Walk through `[5, 3, 3, 8, 1, 6]` with `n = 3`:

| Position `i` | First half | Second half | Answer so far |
|---|---|---|---|
| 0 | 5 (index 0) | 8 (index 3) | 5, 8 |
| 1 | 3 (index 1) | 1 (index 4) | 5, 8, 3, 1 |
| 2 | 3 (index 2) | 6 (index 5) | 5, 8, 3, 1, 3, 6 |

The answer is `[5, 8, 3, 1, 3, 6]`.

The trick is to keep both halves in step. Every position of the answer comes from one position in each half, and the halves keep their own order.
