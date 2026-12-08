A tree has `n` nodes numbered from `0` to `n - 1`, and node `0` is the root. Each node `i` other than the root hangs below the node `parent[i]`. The root has no parent, so `parent[0] == -1`.

A string `s` gives every node a lowercase letter: node `i` holds the letter `s[i]`.

A path is a sequence of distinct nodes where each pair of consecutive nodes is joined by an edge. The length of a path is the number of nodes in it, so a single node is a path of length `1`.

A path is valid when every two neighbouring nodes on it hold different letters.

Return the length of the longest valid path in the tree.

## Constraints

- `n == parent.length == s.length`
- `1 <= n <= 10^5`
- `parent[0] == -1` and `0 <= parent[i] <= n - 1` for every `i >= 1`
- `parent` describes a valid tree rooted at node `0`
- `s` consists of lowercase English letters only
