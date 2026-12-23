An array `nums` holds distinct integers. Empty it one operation at a time. Each operation looks at the front element:

- If it is the smallest value still in the array, remove it.
- Otherwise, move it to the back of the array.

<figure data-figure="question"></figure>

Each removal and each move counts as one operation. Return how many operations it takes to empty the array.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- All values in `nums` are distinct.
