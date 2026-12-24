## Pattern

Breadth-first search: walk the tree one row at a time, building each row from the row above. The last row built is the deepest.

## Key insight

One row, read left to right, gives the next row in left-to-right order. So when a row has no children at all, it is the deepest, and its first node is the answer.

## Questions that lead there

1. Show `question`, the tree first. Which row is the deepest? Which node on it do you want?
2. What if you only followed left children from the root? Show `left-side`, then step through it. Why is 26 the wrong answer, although it is further left?
3. Suppose you hold every node of one row, left to right. Where are the nodes of the next row?
4. In what order must you add the children, so that the next row also reads left to right?
5. Show `rows` at the start, then step through it. Node 26 has no child. Why doesn't the walk stop there?
6. Once a deeper row exists, can any node of the row above still be the answer?
7. How do you know that you have reached the deepest row? Which node of it do you return?
8. How many rows are held at once, and which shape of tree makes them widest?

## Traps

- **Following only left children.** Ask: "What if the left side stops above the deepest row?" Let them run `deep-right-leaf`.
- **Returning the last node read.** Ask: "Which end of the deepest row is read last?" Let them run `bottom-row-split`.
- **Letting a later node at the same depth win.** In a walk that goes down the left side first, ask what "at least as deep" does when two nodes share a depth. Let them run `negative-bottom`.
- **Stopping when the first node of a row has no child.** Ask: "Could another node in this row still have one?" Let them run `example-4`.

## Prerequisites

- Binary trees: a node, its left and right children, and its depth below the root.
- Building one list while reading another.
- Reading a tree written as a list one row at a time, with `null` for a missing child.
