## Pattern

Split a row into stretches, and solve each stretch on its own with a little extra state about the boxes in front of it.

## Key insight

The first box either goes out with what is stuck to its front, or it is joined to a later box of the same colour. Once joined, everything between them is cleared first, and the pair becomes one bigger block. So the best score for a stretch depends on the stretch and on how many boxes are already joined to its front.

## Questions that lead there

1. Take `2, 1, 2`. Which removal first lets the two 2s score together?
2. What does clearing the 1 first earn compared with removing a 2 first?
3. Once a 2 is joined to another 2, how many boxes are in that block, and what is it worth?
4. If the front box has already joined some boxes, how does that change what it is worth when it goes?
5. How many distinct (start, end, joined) states are there, and can you store each answer so none is solved twice?

## Traps

- **Removing the longest run first.** Ask what a short block between two long ones does. Let them run `pocket-trap`.
- **Removing the leftmost run first.** Ask what happens to the boxes on the right if the left end goes first. Let them run `left-pocket`.
- **Forgetting the boxes already joined.** Ask what the front block is worth when it has picked up earlier boxes. Let them run `pocket-long`.

## Prerequisites

- Recursion and memoising results in a table or map.
- Splitting a problem on one index and solving the two halves.
- Counting the cost of a search in terms of states times choices.
