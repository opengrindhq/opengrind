You get a list `nums` of integers, none of them negative. For each number, find the second number to its right that is larger than it.

Start at `nums[i]` and look right, counting only numbers strictly larger than `nums[i]`. The second one you count is the answer. It only has to be larger than `nums[i]`, so it may be smaller than the first one. An equal number is not larger.

Numbers can repeat. Two equal larger numbers count as two.

<figure data-figure="question"></figure>

Return a list `answer` of the same length. `answer[i]` is the value of that second larger number, not its position. If fewer than two numbers to the right are larger, `answer[i]` is `-1`.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
