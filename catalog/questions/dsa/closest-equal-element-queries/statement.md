`nums` is a circular array: its last index sits right next to its first. The distance between two indices is the fewer steps needed to get from one to the other, going either way around the circle.

You are also given `queries`, a list of indices into `nums`. For each query index `q`, find the smallest distance from `q` to another index `j` where `nums[j] == nums[q]`. If no other index holds that value, the answer for that query is -1.

<figure data-figure="question"></figure>

Return one answer per query, in the same order as `queries`. The same index may be asked more than once.

## Constraints

- `1 <= queries.length <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
- `0 <= queries[i] < nums.length`
