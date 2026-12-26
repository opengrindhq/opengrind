## Pattern

Pass a column and a depth down from parent to child, write one record for each leaf, then sort the records by the rules of the answer.

## Key insight

Three numbers decide where a leaf goes: its column, its depth and its value. Once a record holds all three, the order in which the walk found the leaves no longer matters.

## Questions that lead there

1. Show `question`. Which two entries are the children of 3? What does 8 get, when only one entry is left?
2. Why does 2 come before 6 in the answer?
3. If a node is in column 0 at depth 0, where are its two children?
4. Show `walk`, then step through it. Before each step, ask which two entries the next node reads.
5. What makes a node a leaf? Is 7 one, with its left child missing?
6. The walk found 9, 6, 2. Is that the order to return?
7. You could look through all the leaves for each place in the answer. What does that cost with 50,000 leaves?
8. What do you need to know about two leaves to say which comes first? Show `sort-leaves`, then step through it.
9. The rules speak of distance from the leftmost node. Why can you sort by column instead?
10. What if you sort by column only? Show `columns-only`, then step through it.

## Traps

- **Leaving out the depth.** Ask: "Two leaves share a column. Does the smaller value always come first?" Let them run `depth-tie-trap`.
- **Returning the leaves in the order found.** Ask: "Which leaf is further left, and which one does the walk find first?" Let them run `deep-left-leaf`.
- **Leaving out the value.** Ask: "Two leaves share a column and a depth. Which one goes first?" Let them run `tie-same-depth`.
- **Calling a node with one child a leaf.** Ask: "Its left child is missing. Is that enough?" Let them run `one-child-only`.
- **Giving a missing child two entries of its own.** Ask: "Does a -1 have children in the list?" Let them run `depth-tie-trap`.

## Prerequisites

- Binary trees, and handling nodes one level at a time with a queue.
- Sorting by more than one key.
