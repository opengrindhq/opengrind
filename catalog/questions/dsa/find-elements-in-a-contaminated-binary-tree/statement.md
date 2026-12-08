A binary tree was built by these rules. The root has the value `0`. A node with value `x` has a left child, if it has one, with value `2 * x + 1`, and a right child, if it has one, with value `2 * x + 2`.

Then every value in the tree was wiped and set to `-1`. The shape of the tree is unchanged, but all its values are now `-1`. This is the contaminated tree you are given.

Implement the class `FindElements`:

- `FindElements(root)` takes the contaminated tree, works out every value again using the rules above, and keeps what it needs to answer questions later.
- `find(target)` returns `true` if the value `target` is in the recovered tree, and `false` otherwise.

## Constraints

- Every node's value is `-1` in the tree you are given.
- The tree has between `1` and `10^4` nodes.
- The tree is at most 20 levels tall.
- `find` is called between `1` and `10^4` times.
- `0 <= target <= 10^6`
