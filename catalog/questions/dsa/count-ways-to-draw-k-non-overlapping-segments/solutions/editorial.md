## Shift the endpoints and choose 2k values

Sort the segments from left to right and number them 1 to k. Add `i - 1` to both ends of the i-th segment. A shared point becomes a strict step between neighbouring values, and an overlap becomes a repeat. So the adjusted values form one strictly increasing list of `2k` numbers, all between 0 and `n + k - 2`. That gives `n + k - 1` slots.

The mapping goes both ways. Subtract `i - 1` from the i-th pair of values to get the segments back. Any strictly increasing list of `2k` values in those slots gives exactly one legal set. So the answer is the number of ways to choose `2k` slots from `n + k - 1`, taken modulo 10^9 + 7.

Time: `O(n^2)`. Space: `O(n + k)`.

Walkthrough on Example 1, with `n = 6` and `k = 2`, expected output 35:

| Step | What happens | Result |
|---|---|---|
| 1 | Slots are `n + k - 1` | 7 slots, values 0 to 6 |
| 2 | Values needed are `2k` | 4 values |
| 3 | Segments 0 to 2 and 2 to 5 (touching at 2) | Shifts 0 and 1 give 0, 2, 3, 6, strictly increasing |
| 4 | Segments 0 to 3 and 2 to 5 (overlapping) | Shifts 0 and 1 give 0, 3, 3, 6, which has a repeat, so it is rejected |
| 5 | Count the lists | C(7, 4) = 7 × 6 × 5 × 4 / (4 × 3 × 2 × 1) = 35 |

So the answer is 35.
