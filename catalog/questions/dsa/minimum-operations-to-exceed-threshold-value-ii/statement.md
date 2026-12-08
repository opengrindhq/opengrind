You have a list of whole numbers, `nums`, and a threshold, `k`.

One operation does the following:

- Take the two smallest numbers in the list, `x` and `y`, where `x <= y`.
- Remove both of them from the list.
- Put `2 * x + y` back into the list.

An operation can only be done when the list has at least two numbers. The input is always set up so that an answer exists.

Return the fewest operations needed until every number in the list is at least `k`.

## Constraints

- `2 <= nums.length <= 2 * 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
