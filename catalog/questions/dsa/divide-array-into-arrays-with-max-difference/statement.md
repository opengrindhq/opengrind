You receive a list of numbers called `nums`, with a length divisible by 3, along with a positive whole number `k`.

Split the values into groups of three, so that each value is used in exactly one group. A group is good when its largest value minus its smallest value is at most `k`.

Produce groups so that every group is good. The order of the groups, and the order of the values inside a group, do not matter. If no split can make every group good, the answer is an empty list.

## Constraints

- `n == nums.length`
- `1 <= n <= 10^5`
- `n` is a multiple of 3
- `1 <= nums[i] <= 10^5`
- `1 <= k <= 10^5`
