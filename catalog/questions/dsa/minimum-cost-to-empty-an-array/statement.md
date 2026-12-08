You have an array `nums`. Empty it in rounds. Each round looks at the array as it is at that moment, and does one of these:

- If at least three elements remain, choose any two of the first three elements, remove them, and pay the larger of the two.
- If fewer than three elements remain, remove all of them and pay the largest of them.

Return the least total you can pay to empty the array.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^6`
