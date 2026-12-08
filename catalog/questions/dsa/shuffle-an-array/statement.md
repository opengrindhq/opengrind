Design a class `Solution` that holds an integer array and supports two operations:

- `reset()` restores the array to its original order and returns it.
- `shuffle()` returns a random rearrangement of the array. Every rearrangement must be equally likely.

The constructor `Solution(nums)` stores the array. Each call to `shuffle` or `reset` returns a new list, so changing a returned list must not change the stored array.

## Constraints

- `1 <= nums.length <= 50`
- `-10^6 <= nums[i] <= 10^6`
- All the elements of `nums` are unique.
- At most `10^4` calls in total will be made to `reset` and `shuffle`.
