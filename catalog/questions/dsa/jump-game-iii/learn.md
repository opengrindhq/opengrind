## Pattern

Search a graph whose nodes are cells and whose links are jumps. Mark each cell the first time a jump lands on it.

## Key insight

The jumps out of a cell depend only on its value, not on how you got there. A second visit can find nothing new, so each cell needs one visit at most.

## Questions that lead there

1. Show `question`. From the start, which cells can you land on in one jump? And in two?
2. How would you find a zero with no cleverness at all?
3. What could make a single chain go on forever? How many jumps would a shortest chain ever need?
4. Show `chains`, then step through it. Which cell keeps coming back?
5. When the search is on that cell again, can its two jumps land anywhere they didn't land before?
6. So how many visits does each cell need, and what must you remember to stop at that?
7. Show `walk`, then step through it. At cell 4, why is nothing added?
8. What if there is no zero to find? When do you know it's safe to say false? Show `runs-out`, then step through it.
9. How many times can one cell join the waiting list, and how much work is one look?

## Traps

- **Only jumping right.** Ask: "Which jump leads to the zero here?" Let them run `back-jump-needed`.
- **Left jumps below zero.** Ask what the code reads at a negative index. Python reads from the end of the list. Let them run `wrap-around-trap`.
- **No marks.** Ask what happens when two cells jump to each other. Let them run `cycle-of-twos`: without marks it never ends.
- **Looking for any zero in the row.** Ask whether every zero can be reached from the start. Let them run `island-without-zero`.

## Prerequisites

- Lists and indexing.
- Keeping a list of things still to do, and taking from it until it is empty.
