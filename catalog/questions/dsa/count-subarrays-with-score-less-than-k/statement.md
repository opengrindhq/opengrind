You get a list of positive whole numbers. Pick a run of values that sits next to each other in the list. Its score is the sum of its values multiplied by how many values it holds. A single value counts as a run too.

Count the runs whose score is strictly below `k`. Two runs at different positions count separately, even when they hold the same values.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `1 <= k <= 10^15`
