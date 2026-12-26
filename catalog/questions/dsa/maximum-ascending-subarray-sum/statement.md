You are given a list `nums` of positive integers. A stretch is one or more neighbouring values of `nums`, with none skipped. A stretch counts only if each value is strictly greater than the one just before it.

<figure data-figure="question"></figure>

Return the largest total of any stretch that counts.

A single value on its own counts. Two equal values next to each other can't be in the same stretch.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
