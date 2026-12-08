## Best total for each prefix

Let `best[i]` be the largest total you can get from the first `i` elements. The last piece of that split ends at element `i` and has some length from 1 to `k`. Whatever comes before it is a split of the first `i - length` elements, so its total is `best[i - length]`, and the best split of the first `i` elements is the best of these choices:

`best[i - length] + (largest value in the last length elements) * length`

Fill `best` from left to right. `best[0]` is 0, since an empty prefix has no total.

For each `i`, grow the last piece one element to the left at a time. Keep the largest value seen so far in that piece, so each step costs constant time.

Take `arr = [3, 1, 5]` with `k = 2`:

| End `i` | Piece length | Largest in piece | Candidate | `best[i]` |
|---|---|---|---|---|
| 1 | 1 | 3 | 0 + 3 = 3 | 3 |
| 2 | 1 | 1 | 3 + 1 = 4 | |
| 2 | 2 | 3 | 0 + 3 × 2 = 6 | 6 |
| 3 | 1 | 5 | 6 + 5 = 11 | |
| 3 | 2 | 5 | 3 + 5 × 2 = 13 | 13 |

The answer is `best[3] = 13`.

There are `n` ends and at most `k` piece lengths for each, so the table takes O(n × k) time, with O(n) space for the table.

The direct method recomputes each piece's largest value by scanning the piece again. That adds another factor of `k`, so O(n × k^2) time. It is correct and fast enough at these limits, but it pays an extra factor of `k` that the running maximum avoids.
