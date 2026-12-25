A list of numbers is a progression when it has at least two values and the gap between every pair of neighbouring values is the same. For example, `4, 10, 16` is a progression, because every gap is 6. The list `5, 2, 0` is not, because its gaps are -3 and -2.

You are given an array `nums`, and two arrays `l` and `r` of the same length. Query `i` covers the part of `nums` from position `l[i]` through position `r[i]`, both included. The values of that part may be rearranged into any order before you check them.

For each query, return `true` if those values can be rearranged into a progression, and `false` otherwise. Return the answers in the same order as the queries.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 500`
- `1 <= l.length == r.length <= 500`
- `0 <= l[i] < r[i] < nums.length`
- `-10^5 <= nums[i] <= 10^5`
