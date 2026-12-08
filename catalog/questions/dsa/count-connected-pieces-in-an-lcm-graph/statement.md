You get a list `nums` of distinct positive integers and a positive integer `threshold`.

Build a graph with one node for each entry of `nums`. Node `i` carries the value `nums[i]`. Two nodes share an edge when the least common multiple of their values is at most `threshold`.

Return the number of connected groups in the graph. A node with no edges is a group on its own.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- Every value in `nums` is different.
- `1 <= threshold <= 2 * 10^5`
