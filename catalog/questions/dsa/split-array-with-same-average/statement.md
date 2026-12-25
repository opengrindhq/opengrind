You have a list of non-negative integers, `nums`. Put every number into group A or group B. Neither group may be empty, and the two groups must have the same average. The average of a group is its sum divided by how many numbers it holds.

<figure data-figure="question"></figure>

Return `true` if such a split exists, and `false` otherwise. The groups may have different sizes, and values may repeat. A list with one number can't be split, so its answer is `false`.

## Constraints

- `1 <= nums.length <= 30`
- `0 <= nums[i] <= 10^4`
