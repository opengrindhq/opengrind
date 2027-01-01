You get a list `nums` of distinct positive integers and a positive integer `threshold`.

Build a graph with one node for each value in `nums`. Two nodes share an edge when the least common multiple of their values is at most `threshold`. The least common multiple is the smallest positive integer that both values divide.

Two nodes are in the same group when a path of edges links them. Return the number of groups. A node with no edges is a group on its own.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- Every value in `nums` is different.
- `1 <= threshold <= 2 * 10^5`
