An array `nums` holds distinct integers. Work through it one operation at a time until it is empty. Each operation looks at the front element:

- If the front element is the smallest value still in the array, remove it.
- Otherwise, move the front element to the back of the array.

Each removal and each move counts as one operation. Return how many operations it takes to empty the array.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- All values in `nums` are distinct.
