## Pattern

Level-by-level traversal, with the direction of each level flipped.

## Key insight

The nodes of a level always stay in left-to-right order. Only the order in which their values are written changes, so reversing the written values on every other level gives the zigzag.

## Questions that lead there

1. Write the levels of a small tree in plain left-to-right order. Which levels need to change?
2. Does reversing a level's nodes change which children the next level has?
3. Which level should be written left to right first?
4. What is the first level that is written right to left?
5. How many levels does a tree of n nodes have at most, and how many values are written in all?

## Traps

- **The root's direction.** Ask: "Which way is the first level written?" Let them run `second-level-trap`.
- **Forgetting to switch.** Ask: "What happens to the second level?" Let them run `unbalanced-trap`.
- **Empty tree.** Ask what should come back when there are no nodes. Let them run `empty-tree`.

## Prerequisites

- Breadth-first traversal of a tree with a queue or a list of the current level.
- Reversing a list.
