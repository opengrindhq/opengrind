A rooted tree has `n` nodes, numbered from 0 to `n - 1`. Node 0 is the root. `parent[i]` is the parent of node `i`, and `parent[0]` is -1. The numbers are in no special order, so a parent can have a bigger number than its child. Node `i` has the lowercase letter `s[i]`.

Every node except the root now looks at its ancestors, the nodes on its way up to the root. It finds the closest one with its own letter:

- If there is one, the node detaches from its parent and attaches under that ancestor. If that ancestor is already its parent, nothing changes.
- If there is none, the node stays where it is.

All nodes change at the same moment, so every choice is made on the original tree. A node that moves doesn't cut the links below it: a child leaves only if its own rule says so.

Return a list `answer` of length `n`, where `answer[i]` is the size of node `i`'s subtree in the final tree. The size counts node `i` and every node below it.

The picture shows the fourth example, before and after the change.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, and `parent` and `s` both have length `n`.
- `parent[0]` is -1, and `0 <= parent[i] <= n - 1` for every other `i`.
- `parent` describes a valid tree rooted at node 0.
- `s` has only lowercase English letters.
