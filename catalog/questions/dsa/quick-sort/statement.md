Given an integer array `nums`, return a new array with the same values in ascending order. Equal values all stay in the answer.

The exercise is quick sort. Each pass takes the rightmost value of the piece being sorted as the pivot and puts it in its final place. Then the pieces on either side of the pivot are sorted the same way. The tests compare only the returned array, so they cannot tell which pivot you used; the answer is the same either way.

## Constraints

- `0 <= nums.length <= 2 * 10^4`
- `-10^9 <= nums[i] <= 10^9`
