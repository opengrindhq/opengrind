## Pattern

Give every node a place from its path, write one record for each node, then sort the records by the rules of the answer.

## Key insight

Three facts decide where a node lands in the answer: its column, its row and its value. Once a node's record holds all three, the order of the walk no longer matters.

## Questions that lead there

1. Show `question`. Which column is each node in? Which two nodes share a cell?
2. You know a node's column and row. Where are its two children?
3. With every place known, how would you build one column? Show `scan`, then step through it.
4. How many nodes does each step check? What does that cost when the tree is one long chain to the left?
5. Show `give-places`, then step through it. The walk meets the 3 before the 5. Does that lose anything?
6. Pick two records. What do you compare first? What if that is equal, and what if the next is equal too?
7. Show `cut-columns`, then step through it. When do you start a new list?
8. Could a walk that goes level by level skip the sort? Show `walk-order`, then step through it.

## Traps

- **Keeping the walk's order inside a cell.** Ask: "Two nodes share a cell. Which one goes first, the left one or the smaller one?" Let them run `tie-trap`.
- **Forgetting the row.** Ask: "Can a depth-first walk meet a low node in a column before a higher one?" Let them run `preorder-trap`.
- **Listing columns in the order they were found.** The root's column is found first, but it is rarely the leftmost. Let them run `left-chain`.
- **Sorting a whole column by value.** Ask: "The 7 is the largest in its column. Why is it first?" Let them run `example-4`.

## Prerequisites

- Binary trees, and a walk that visits every node once.
- Sorting by more than one key.
