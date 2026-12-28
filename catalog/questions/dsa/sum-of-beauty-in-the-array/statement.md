You are given an array of integers `nums`. Every index `i` except the first and the last gets a score:

- **2** if `nums[i]` is greater than every value before it and less than every value after it.
- **1** if it doesn't score 2, but `nums[i - 1] < nums[i] < nums[i + 1]`.
- **0** otherwise.

<figure data-figure="question"></figure>

Return the sum of the scores.

Values can repeat. Equal values are neither greater nor less than each other.

## Constraints

- `3 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
