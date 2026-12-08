## Pattern

A walk one row at a time, where each node gets a position number. The gaps show up in the arithmetic, so the empty spots never have to be stored.

## Key insight

Give every node the number it would have in a full tree: the root is 0, a left child is twice its parent's number, and a right child is twice that plus one. A row's width is its last number minus its first, plus one. Measure numbers from the row's first node as you go down, so they stay small even on a deep tree.

## Questions that lead there

1. What does a row's width count: its nodes, or the distance between its outermost nodes?
2. If the tree were full, where would each child sit compared with its parent?
3. Could you give every node that number while you walk down the tree?
4. Which two nodes on a row decide how wide the row is?
5. On a very deep tree, what would happen to those numbers, and what could you subtract to stop it?

## Traps

- **Counting nodes.** Ask: "Does an empty spot between two nodes count toward the width?" Let them run `gap-between-children`.
- **Assuming the bottom row is the widest.** Ask: "Could a row in the middle be wider than the bottom one?" Let them run `narrow-bottom`.

- **Letting the numbers grow with depth.** Ask: "What is the number of a right child 60 rows down, if you never subtract anything?" Let them run `right-spine-pairs`.

## Prerequisites

- Binary trees, and walking a tree one level at a time.
- Numbering the nodes of a full binary tree, where a parent at p has children at 2p and 2p+1.
