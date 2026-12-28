A rooted tree has `n` nodes, numbered from 0 to `n - 1`. You are given `parent`, where `parent[i]` is the parent of node `i`. Node 0 is the root, so `parent[0]` is -1.

The ancestors of a node are its parent, its parent's parent, and so on up to the root. A node's descendants are all the nodes that have it as an ancestor. A node is neither its own ancestor nor its own descendant.

Users lock and unlock the nodes. Every node starts unlocked, and a locked node is held by one user.

Build a class `TreeLocks` with these methods:

- `TreeLocks(parent)` sets up the tree.
- `lock(num, user)` locks node `num` for `user`. It works only when node `num` is unlocked. Locks on other nodes don't matter.
- `unlock(num, user)` unlocks node `num`. It works only when `user` is the one who holds it.
- `upgrade(num, user)` locks node `num` for `user` and unlocks every locked descendant of it, whoever holds them. It works only when all three of these are true:
  - node `num` is unlocked,
  - at least one descendant of node `num` is locked,
  - no ancestor of node `num` is locked.

Each method returns `true` when it works. Otherwise it returns `false` and changes nothing.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 2000`
- `parent.length == n`
- `parent[0] == -1`
- `0 <= parent[i] <= n - 1` for every other node `i`, and every node leads up to the root.
- `0 <= num <= n - 1`
- `1 <= user <= 10^4`
- At most 2000 calls in total are made to `lock`, `unlock` and `upgrade`.
