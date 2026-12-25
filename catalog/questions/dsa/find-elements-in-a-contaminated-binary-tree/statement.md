A binary tree was built by these rules:

- The root has the value `0`.
- The left child of a node with value `x`, if it has one, has the value `2x + 1`.
- The right child of a node with value `x`, if it has one, has the value `2x + 2`.

Then the tree was contaminated: every value was changed to `-1`. No node was added, moved or removed.

<figure data-figure="question"></figure>

Implement the class `FindElements`:

- `FindElements(root)` takes the root of the contaminated tree and recovers its values.
- `find(target)` returns `true` if some node of the recovered tree has the value `target`, and `false` otherwise.

## Constraints

- The tree has between `1` and `10^4` nodes, and every value in it is `-1`.
- The tree has at most 20 levels, counting the root's.
- `find` is called between `1` and `10^4` times.
- `0 <= target <= 10^6`
