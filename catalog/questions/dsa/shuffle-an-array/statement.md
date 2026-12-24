Design a class `Solution` that holds an integer array. It can return the array in its original order, or in a random order.

- `Solution(nums)` stores the array.
- `shuffle()` returns all the values in a random order. Every possible order must be equally likely.
- `reset()` returns the values in the order the constructor got them, however many shuffles came before.

Each call returns a new list. Changing a returned list must not change the stored array.

<figure data-figure="question"></figure>

The shuffles in the examples show one possible result. Any order is accepted, but over many shuffles all orders must come up evenly.

## Constraints

- `1 <= nums.length <= 50`
- `-10^6 <= nums[i] <= 10^6`
- All the values in `nums` are different.
- At most `10^4` calls in total are made to `reset` and `shuffle`.
