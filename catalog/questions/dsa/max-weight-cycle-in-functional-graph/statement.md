Each node of a graph has exactly one outgoing edge. Node `i` points to node `target[i]`, and that edge has weight `weight[i]`. Since every node has an edge out, following edges from any node always ends up going around a cycle. A cycle can be a single node that points to itself.

Return the largest total weight of any cycle in the graph. The total weight of a cycle is the sum of the weights of its edges. The answer may be negative.

## Constraints

- `1 <= target.length <= 10^5`
- `weight.length == target.length`
- `0 <= target[i] < target.length`
- `-10^4 <= weight[i] <= 10^4`
