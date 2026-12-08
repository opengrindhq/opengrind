A rooted tree has `n` nodes numbered from 0 to `n - 1`. Node `i` has the parent `parent[i]`. The root is node 0, so `parent[0]` is `-1`. The ancestors of a node are its parent, its parent's parent, and so on up to the root. A node is a descendant of another node when the other node is one of its ancestors. A node is never its own ancestor or descendant. Users can lock nodes, unlock them, and upgrade them.

Build a class `TreeLocks` with these methods:

- `TreeLocks(parent)` builds the structure from the parent array.
- `lock(num, user)` locks node `num` for `user` and returns `true`, but only when node `num` is unlocked. Otherwise it returns `false` and changes nothing.
- `unlock(num, user)` unlocks node `num` and returns `true`, but only when node `num` is locked by this same `user`. Otherwise it returns `false` and changes nothing.
- `upgrade(num, user)` locks node `num` for `user` and unlocks every locked descendant of `num`, whichever user locked them. It returns `true` only when all three of these hold: node `num` is unlocked, node `num` has at least one locked descendant (locked by any user), and node `num` has no locked ancestor. Otherwise it returns `false` and changes nothing.

## Constraints

- `2 <= n <= 2000`
- `parent[0] == -1`, and `0 <= parent[i] <= n - 1` for every `i` after 0
- `parent` describes a valid tree
- `0 <= num <= n - 1` and `1 <= user <= 10^4`
- At most 2000 calls in total are made to `lock`, `unlock` and `upgrade`
