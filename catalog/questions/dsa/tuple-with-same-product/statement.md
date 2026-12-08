Take a list `nums` of distinct positive whole numbers. Pick four different positions in the list and read the numbers there as a tuple `(a, b, c, d)`. A tuple is good when the product of its first two numbers equals the product of its last two, so `a * b = c * d`.

Two tuples are different whenever any position differs, so putting the same numbers in another order gives a new tuple. Return how many good tuples there are.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^4`
- All values in `nums` are distinct.
