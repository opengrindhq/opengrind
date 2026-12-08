You get an integer array `nums` that may hold repeated values. Build a picker from it, then answer many requests. Each request gives a `target` that appears in `nums`, and the picker returns an index `i` where `nums[i] == target`. When several indices match, each one must be equally likely to be returned.

Implement the `Solution` class:

- `Solution(nums)` stores the array.
- `pick(target)` returns a random index `i` with `nums[i] == target`.

Each call is random on its own: earlier answers don't change later ones. Answers are checked for validity, and over a long run of calls for one value, for fairness.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `-2^31 <= nums[i] <= 2^31 - 1`
- `target` is a value that appears in `nums`
- At most `10^4` calls are made to `pick`.
