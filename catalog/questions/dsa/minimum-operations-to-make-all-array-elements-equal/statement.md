You get a list of positive integers, `nums`, and a list of target values, `queries`. The values in `nums` can repeat and come in any order.

One step adds 1 to a number or subtracts 1 from it. For each target, find the fewest steps that make every number in `nums` equal to that target.

Each target starts again from the original `nums`. Return one answer per target, in the order of `queries`.

<figure data-figure="question"></figure>

An answer can be too large for a 32-bit integer.

## Constraints

- `1 <= nums.length, queries.length <= 10^5`
- `1 <= nums[i], queries[i] <= 10^9`
