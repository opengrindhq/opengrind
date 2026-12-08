## Pattern

Walk the tree one level at a time, then filter the level that holds the target by parent.

## Key insight

Cousins and siblings both sit on the target's level. The only difference is the parent, so a node is a cousin exactly when its parent is not the target's parent.

## Questions that lead there

1. How can you find which depth the target is on before you have looked at it?
2. Are the target's siblings in the answer? Why or why not?
3. What single fact separates a cousin from a sibling?
4. If you walk the tree level by level, what do you need to remember about each node?
5. Once you reach the target's level, do you need any other level?

## Traps

- **Counting siblings.** Ask whether two children of the same parent count as cousins. Let them run `sibling-trap`.
- **Only looking right of the target.** Ask what happens to nodes left of the target on its level. Let them run `left-cousins-trap`.
- **Returning in walk order.** The walk finds nodes left to right, not in value order. Let them run `unsorted-values`.

## Prerequisites

- Breadth-first traversal of a binary tree.
- Tracking a parent while moving down to children.
