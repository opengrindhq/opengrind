## Sum every pair of runs

Pick a start for the run of length `first_len` and a start for the run of length `second_len`. If the two runs do not share a position, add their elements directly and keep the largest total.

This is correct, since every valid pair is checked. Each pair costs time proportional to the two run lengths, and there are about n squared pairs. It is fine on small arrays. At the largest size of 1000 it still does far more work than the method below. Space is constant.

## Prefix sums and a left-to-right sweep

Build prefix sums, so the total of any run is one subtraction. Then think about the two runs in order. Call the earlier run `A` and the later one `B`. When `B` starts at position `s`, the best `A` that is allowed is the best run of its length that ends at or before `s`.

So sweep `s` from left to right. Each step adds one new `A` run to the best seen so far, which ends exactly at `s`. Then add the `B` run that starts at `s` to that best value, and keep the largest result.

The two lengths can come in either order, so run the sweep twice: once with `first_len` as `A`, and once with `second_len` as `A`. Keep the larger of the two results.

On the second example, `nums = [4, 1, 9, 0, 0, 6]`, with `first_len = 2` and `second_len = 1`: the best arrangement puts the run `1, 9` (sum 10) first and the single `6` after it. The sweep finds this as 10 + 6 = 16 when it reaches the 6.

This takes O(n) time, since each position is visited once per order, and O(n) space for the prefix sums.
