You have an array of integers, `nums`. Values can repeat. Empty it in rounds. Each round looks at the array as it is at that moment, and does one of these:

- If at least three elements remain, choose any two of the first three, remove them, and pay the larger of the two. The others stay in order.
- If one or two elements remain, remove them all and pay the largest of them.

<figure data-figure="question"></figure>

Return the least total you can pay to empty the array.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^6`
