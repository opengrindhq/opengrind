## Pattern

Find all the nodes on one level of a tree, then change the children of those nodes only.

## Key insight

Only the nodes on the level just above the new row get new children. Each old subtree moves down as one piece, under the new child on its own side, so nothing inside it changes.

## Questions that lead there

1. Show `question`. Where will the new row go? Which nodes will have different children afterwards?
2. With no cleverness at all, how could you build the changed tree? How many nodes does that copy?
3. Show `one-node`, only the tree as given. What does 7 need, and where should its two old subtrees go? Then step through the rest.
4. Does anything inside the subtree of 4 change when it moves down?
5. For a new row at level 3, which nodes do you need? You start with only the root. Show `walk-down`, then step through it.
6. How many times do you replace the list for a new row at level 4? And at level 2?
7. What if the new row is level 1? Show `depth-one`, then step through it.
8. One version skips leaves above the new row. Another moves only the old left subtrees. What does each get wrong? Show `skipped-leaf`, then `lost-subtree`.
9. How many nodes does the walk visit when the new row is near the top? And when it is at the bottom?

## Traps

- **Skipping a leaf above the new row.** Ask: "Does the new row need nodes under a leaf too?" Let them run `leaf-under-row`.
- **Losing the right subtree.** Ask: "Where does the old right child go now?" Let them run `right-branch-trap`.
- **Missing depth 1.** Ask which node is above the top level. Let them run `single-root` and `new-root-over-branch`.
- **Walking one level too far.** The list must stop just above the new row, not on it. Let them run `three-level-row`, where the new row goes below every leaf.

## Prerequisites

- Binary trees: the root, a node's left and right children, a leaf, and a subtree.
- Levels: the root is level 1, its children are level 2, and so on.
- Making a new node with a value and two children.
