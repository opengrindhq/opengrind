You are given a list of whole numbers and a whole number `k`. For each position in the list you may add one whole number from `-k` to `k` to the value there. Each position can be changed at most once, and some can be left alone.

The spread of a list is its largest value minus its smallest value. After making your changes, the spread should be as small as possible.

Return the smallest spread you can reach.

## Constraints

- `1 <= nums.length <= 10^4`
- `0 <= nums[i] <= 10^4`
- `0 <= k <= 10^4`
