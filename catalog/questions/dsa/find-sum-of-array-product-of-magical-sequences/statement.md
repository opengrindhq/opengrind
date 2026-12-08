You are given two counts, `m` and `k`, and a list of numbers `nums`. Build every ordered list of `m` picks, where each pick is a position in `nums`. A position may be picked more than once, and the order of the picks matters.

For each list, take the position number of each pick (the first position is 0) as an exponent of two, and add up those powers of two. If that total has exactly `k` ones in its binary form, the list counts. The weight of a counting list is the product of the values at its picked positions.

Return the total weight of all counting lists, modulo 1000000007.

## Constraints

- `1 <= m <= 20`
- `1 <= nums.length <= 30`
- `1 <= k <= 40`
- `0 <= nums[i] <= 10^9`
