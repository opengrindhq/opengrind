You are given a list of positive integers, `nums`, and a threshold, `k`. The list can hold the same number more than once, in any order.

One operation does the following:

- Take the two smallest numbers in the list, `x` and `y`, where `x <= y`.
- Remove both of them from the list.
- Put `2 * x + y` into the list.

<figure data-figure="question"></figure>

An operation needs at least two numbers in the list. The input always has an answer.

Return the fewest operations needed until every number in the list is at least `k`. Return `0` if every number already is.

## Constraints

- `2 <= nums.length <= 2 * 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
