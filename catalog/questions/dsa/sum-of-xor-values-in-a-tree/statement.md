You are given a rooted tree with `n` nodes, numbered from 0 to `n - 1`. The array `parent` gives the parent of each node, and exactly one node has parent `-1`: that node is the root. The array `value` gives each node a value.

For each node, take the node together with every node below it in the tree, and XOR the values of all of them (the bitwise exclusive or). Do this for every node, then add up the results.

Return that sum modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `parent` and of `value`
- Exactly one entry of `parent` is `-1`; every other entry is a node index from 0 to `n - 1`
- The parent links form a single tree with no cycles
- `0 <= value[i] <= 10^9`
