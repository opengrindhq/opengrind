Given a list of integers `nums`, return the same values sorted from smallest to largest. Values can be negative and can repeat. Every copy stays in the result.

Use merge sort: split the list in half, sort each half the same way, then join the sorted halves into one ordered list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `-5 * 10^4 <= nums[i] <= 5 * 10^4`
