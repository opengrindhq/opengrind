A tree has `n` nodes numbered from `0` to `n - 1`, and node `0` is the root. Every other node `i` hangs below node `parent[i]`. The root has no parent, so `parent[0]` is `-1`. A parent's number can be larger than its child's.

The string `s` gives every node a letter: node `i` holds `s[i]`.

A **path** is a chain of different nodes where each node is joined by an edge to the next. It can start and end at any node, and it doesn't have to pass through the root. Its length is the number of nodes on it.

A path is **valid** when no two neighbours on it hold the same letter. A single node is always a valid path, of length `1`.

Return the length of the longest valid path in the tree.

<figure data-figure="question"></figure>

## Constraints

- `n == parent.length == s.length`
- `1 <= n <= 10^5`
- `parent[0] == -1` and `0 <= parent[i] <= n - 1` for every `i >= 1`
- `parent` describes a valid tree rooted at node `0`
- `s` consists of lowercase English letters only
