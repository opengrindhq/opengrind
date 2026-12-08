## Pattern

Find the nodes on one level of a tree, then change only those nodes.

## Key insight

Only the nodes on the level just above the new row change, and each one gains two children. The subtrees that were there are not rebuilt; each one is moved down by pointing the new child at it. A walk that stops at the right level does all the work.

## Questions that lead there

1. Which nodes actually change when a row is added, and at which level are they?
2. How do you get every node on one level, without touching anything below that level?
3. What should happen to a node on that level that has no children at all?
4. Where does the old left child go, and where does the old right child go?
5. What does the depth 1 case need, since there is no level above the new row?

## Traps

- **Skipping leaves on the level above.** A leaf still gets two new children. Let them run `leaf-under-row`.
- **Dropping the right subtree.** The old right subtree has to move under the new right node. Let them run `right-branch-trap`.
- **Missing the depth 1 case.** Without it, the tree comes back unchanged. Let them run `single-root` and `new-root-over-branch`.

## Prerequisites

- Binary trees: children, and what makes a node a leaf.
- Walking a tree one level at a time with a list.
- Creating a node with a value and two children.
