## Trying every pairing

A list of even length can be split into pairs in many ways. Trying each way and checking every pair is correct, but the number of ways grows too fast to be useful past a handful of values.

## Count values by leftover

Two values make a pair whose sum is a multiple of `k` exactly when their leftovers after dividing by `k` add up to `k`, or both leftovers are 0. So each value belongs to a group, one group per leftover from 0 to `k - 1`, and groups have partners: group `r` pairs with group `k - r`.

A group needs a partner group of the same size, because each value in it needs a partner from the other side. A group that is its own partner, 0 or `k / 2`, can only pair with itself, so its size must be even.

If every group passes this check, the values can be paired off, and the answer is `true`.

Walk through `arr = [4, 8, 3, 9, 7, 5]` with `k = 6`. The leftovers are 4, 2, 3, 3, 1 and 5:

| Leftover | Count | Partner | Check |
|---|---|---|---|
| 0 | 0 | 0 | even, passes |
| 1 | 1 | 5 (count 1) | matches |
| 2 | 1 | 4 (count 1) | matches |
| 3 | 2 | 3 (itself) | even, passes |
| 4 | 1 | 2 (count 1) | matches |
| 5 | 1 | 1 (count 1) | matches |

Every check passes, so the answer is `true`, with pairs (4, 8), (3, 9) and (7, 5).

Counting takes one pass over the values, and checking takes one pass over the `k` groups: O(n + k) time and O(k) space.
