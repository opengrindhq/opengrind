You are given two lists of positive integers, `nums` and `target`, of the same length.

One operation picks two different positions `i` and `j` in `nums`. It adds 2 to `nums[i]` and subtracts 2 from `nums[j]`.

The two lists are **similar** when each value appears the same number of times in both. The order doesn't matter.

Return the fewest operations that make `nums` similar to `target`. The tests always make this possible.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length == target.length <= 10^5`
- `1 <= nums[i], target[i] <= 10^6`
- `nums` can always be made similar to `target`.
- Values may repeat, in either list.
