A rooted tree has `n` nodes numbered from 0 to `n - 1`. Node 0 is the root. `parent[i]` is the parent of node `i`, and `parent[0]` is -1. Every node `x` has a lowercase letter `s[x]`.

All nodes from 1 to `n - 1` change at the same moment, and every change is decided from the original tree. For each such node `x`, look at its proper ancestors in the original tree and find the closest one `y` with the same letter as `x`. If there is one, detach `x` from its parent and attach it under `y`. If there is none, `x` stays where it is.

Return an array `answer` of size `n`. For each index `i`, `answer[i]` counts the nodes below `i` in the final tree, including `i` itself.

## Constraints

- `parent.length` and `s.length` both equal `n`, and `1 <= n <= 10^5`
- `parent[0] == -1`, and `0 <= parent[i] <= n - 1` for every `i >= 1`
- `parent` describes a valid tree rooted at node 0
- `s` consists only of lowercase English letters
