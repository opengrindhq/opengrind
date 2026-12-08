## Pattern

Go down the tree one level at a time, and keep only what the last level needs.

## Key insight

Walking level by level reaches every node once, and the last level that has any nodes is the deepest. So you only need the sum of the level you are on, and you can stop as soon as the next level is empty.

## Questions that lead there

1. If you walk the whole tree for each depth, how many walks does a skewed tree of 10,000 nodes need?
2. In what order do the nodes come if you go down the tree one level at a time?
3. When is the level you are on the deepest one?
4. What do you have to carry from one level to the next?
5. Which nodes count, and which ones only lead to nodes that count?
6. If the deepest level has two leaves, how many values does the answer add?

## Traps

- **Counting leaves at any depth.** Ask whether a leaf higher up sits at the greatest depth. Let them run `trap-leaves-two-depths`.
- **Returning one value.** Ask what the answer is when two leaves share the deepest level. Let them run `trap-two-leaves`.
- **A tree with one node.** The root alone is the deepest level, so the answer is its value. Let them run `single-node`.

## Prerequisites

- Binary trees: a node has a left child and a right child, either of which can be missing.
- Breadth-first search with a queue.
- Why a recursive walk can run out of depth on a tree that is very tall.
