Given an integer array `nums`, repeat the following operation until at most 2 elements remain. Each operation removes two elements in one of three ways: the first two elements, the last two elements, or the first and the last element. The score of an operation is the sum of the two removed elements.

If two elements remain from the start, no operation is done.

Return the maximum total score you can get.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
