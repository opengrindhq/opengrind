Two inputs arrive: a list of whole numbers called `nums`, and a single whole number `k`.

Cut `nums` into one or more non-empty contiguous pieces. For each piece, look at its values and throw away every value that appears only once inside that piece. The price of the piece is `k` plus the number of values left over. The cost of a cut is the sum of the prices of its pieces.

Return the least cost over all the ways to cut `nums`.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] < nums.length`
- `1 <= k <= 10^9`
