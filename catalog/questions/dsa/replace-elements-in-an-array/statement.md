You get a list of distinct positive integers called `nums`, and a list of `operations`. Each operation is a pair `[old, new]`: find the value `old` in the list and replace it with `new`.

Carry out the operations in order, each on the list the one before it left. Return the final list.

When an operation runs, `old` is always in the list and `new` never is. So `old` may be a value that an earlier operation put there, and `new` may be one that an earlier operation replaced.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length, operations.length <= 10^5`
- `1 <= nums[i], old, new <= 10^6`
- The values in `nums` are distinct.
- When an operation runs, its `old` is in the list and its `new` is not.
