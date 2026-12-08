## Check every pair of ends

Start at each position and extend the run to the right, keeping a running total of its values. Whenever the first and last values of the run are exactly `k` apart, the run is good, so compare its total with the best so far. Every run is checked once, which means about `n²/2` runs for `n` numbers: O(n²) time and O(1) extra space. That is correct, but it is too slow for a hundred thousand numbers.

## Remember the best earlier start for each value

Keep a running total `P`, where `P` is the sum of all values before the current position. The total of the run from start `i` to end `j` is `P[j + 1] - P[i]`. For a fixed end, the good starts are the earlier positions whose value is exactly `k` above or `k` below the end's value. Among starts with the same value, the one with the smallest `P[i]` gives the largest total, so the table only needs the smallest running total seen for each value.

Walk through the array once. At each element `x`, with `P` the running total before it, check the two keys `x - k` and `x + k` in the table. For each key that is present, the total of the run from that start to here is `P + x` minus the stored total. Then store `P` under the key `x`, if it is smaller than what is already there, and add `x` to `P`. The answer is the largest total found, or 0 if none was found.

On the first example, `nums = [4, 2, 7, 3, 9]` with `k = 2`, the running totals before each position are 0, 4, 6, 13 and 16. The table holds `4 → 0`, then `2 → 4`, then `7 → 6`. At the last element, 9, the key 7 is present with stored total 6. The running total ending here is 25, so the total is `25 - 6 = 19`, which is the answer.

This takes O(n) time, since each element does a constant number of lookups, and O(n) space for the table.
