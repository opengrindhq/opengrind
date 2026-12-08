## Rescan array after each query

Apply each query to `nums[index] += val`, then scan all elements in `nums` to sum those with `x % 2 == 0`. Repeating this full pass for every query requires O(n * q) time and O(1) auxiliary space, which is too slow when `n` and `q` reach 10,000.

## Maintain running sum of even values

Each query changes only a single element in `nums`. Instead of recalculating the sum of all even numbers from scratch, maintain a single integer `even_sum` tracking this total.

Before applying `nums[index] += val`, inspect the element's current value:
- If `nums[index]` is currently even, subtract it from `even_sum`.

Then update `nums[index] += val`. Inspect the element's new value:
- If `nums[index]` is now even, add the new value to `even_sum`.

Append `even_sum` to the answer list. This handles all four parity transitions cleanly:
- even to even: subtracts old value, adds new value (net change `+val`).
- even to odd: subtracts old value (removed from even sum).
- odd to even: adds new value (newly included in even sum).
- odd to odd: no change to `even_sum`.

In the first example, `nums = [2, 1, 4, 7]`. Initially, evens are 2 and 4, so `even_sum = 6`:

| Query | Target | Old val | Action on old | New val | Action on new | `even_sum` |
|---|---|---|---|---|---|---|
| `[3, 1]` | `nums[1]` | 1 (odd) | None | 4 (even) | `+ 4` | 6 + 4 = 10 |
| `[-2, 0]` | `nums[0]` | 2 (even) | `- 2` | 0 (even) | `+ 0` | 10 - 2 + 0 = 8 |
| `[4, 2]` | `nums[2]` | 4 (even) | `- 4` | 8 (even) | `+ 8` | 8 - 4 + 8 = 12 |
| `[1, 3]` | `nums[3]` | 7 (odd) | None | 8 (even) | `+ 8` | 12 + 8 = 20 |

Computing the initial even sum takes O(n) time, and each of the `q` queries updates the running total in O(1) time: total time O(n + q) and O(1) auxiliary space beyond the output array.
