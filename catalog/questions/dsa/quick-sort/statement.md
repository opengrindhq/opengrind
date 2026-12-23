Given an integer array `nums`, return a new array with the same values in ascending order. A value that repeats appears as many times in the answer as in `nums`. An empty array gives an empty array.

<figure data-figure="question"></figure>

Sort it with quick sort, not a library call. Use the rightmost value of the piece being sorted as the pivot: one pass puts it in its final place, then the values on each side of it are sorted the same way.

The tests compare only the returned array.

## Constraints

- `0 <= nums.length <= 2 * 10^4`
- `-10^9 <= nums[i] <= 10^9`
