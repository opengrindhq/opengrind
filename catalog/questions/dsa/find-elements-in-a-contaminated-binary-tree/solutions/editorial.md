## Walk the whole tree on every find

Every node now says `-1`, so no node can tell us its own value. But the shape is intact, and the rules turn shape into values.

The root is 0. A left child is `2x + 1` and a right child is `2x + 2`, where `x` is the parent's value. So a walk from the root can carry each value down to the next node.

The simplest class keeps only the root. Each `find` walks the tree, works out values on the way, and stops when it meets the target. Nodes still to visit wait on a stack, a pile where the last one added comes off first. Each waits with its value.

The picture below answers the three finds of the first example. Watch the row of visits: the second find works out the same four values again.

<figure data-figure="walk-again"></figure>

This is correct, because a walk only gives up once it has checked every node. But a target that isn't there costs a visit to all `n` nodes. With 10,000 nodes and 10,000 such finds, that is 100 million visits.

For `q` finds the time is O(n · q). The stack holds at most one more node than the tree has levels, so the space is O(h), where `h` is the height.

## Recover once into a set

The values depend only on the shape and the rules. Neither changes between finds, so one walk can work out every value for good.

Do that walk in the constructor, and put each value in a hash set. A hash set answers "is this in here?" in about one step, however much it holds.

The walk is short to write with recursion, a function that calls itself. `recover(node, value)` adds `value` to the set. Then it calls itself on the left child with `2x + 1` and on the right child with `2x + 2`. When there is no node, it returns and adds nothing.

The picture below runs it on the first example. The sentence gives the sum behind each value. A grey value has a place but no node, so it stays out of the set.

<figure data-figure="recover-once"></figure>

After that, `find(target)` only looks in the set.

<figure data-figure="look-up"></figure>

### Why it's correct

The walk starts from the one value we know. Each call gets the right value from its parent, so every value in the set is right. The walk also reaches every node, so no value is left out.

Two slips break this:

- **Using `2x + 1` for both children.** On `root = [-1, -1, -1]`, the right child gets 1 instead of 2. Then `find(2)` returns false, but the answer is true.
- **Stopping when the left child is missing.** A node can still have a right child. On `root = [-1, null, -1, null, -1]`, the walk ends at the root, and `find(6)` returns false. The answer is true.

### Cost

The constructor visits each of the `n` nodes once, so it takes O(n) time. Each `find` takes O(1) time on average. The set holds `n` values, so the space is O(n). The recursion adds one waiting call per level, at most 21 here.
