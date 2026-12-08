## Merge in one pass, then gather the nonzero values

Work on a copy and do the steps exactly as they are described, from left to right. When two neighbours are equal, double the left one and set the right one to zero. Each step looks at the values that the earlier steps left, so the steps must run in order.

When every step is done, the only job left is the zeros. Copy the nonzero values, in their current order, to the front of the result. Fill the rest of the result with zeros.

Walk through the first example, `nums = [3, 3, 3, 3]`:

| Step | Pair | Action | Array |
|---|---|---|---|
| start | | | `[3, 3, 3, 3]` |
| 0 | 3, 3 | double left, zero right | `[6, 0, 3, 3]` |
| 1 | 0, 3 | skip | `[6, 0, 3, 3]` |
| 2 | 3, 3 | double left, zero right | `[6, 0, 6, 0]` |

The nonzero values are `6, 6`. Pad with two zeros to get `[6, 6, 0, 0]`.

The merge pass reads each pair once: O(n) time. The copy and the result take O(n) space.
