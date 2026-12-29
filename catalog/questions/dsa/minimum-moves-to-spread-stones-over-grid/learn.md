## Pattern

Bitmask dynamic programming: one least total for each set of empty cells already filled.

## Key insight

Two ways of filling the same set of cells have used the same spare stones, and leave the same cells and stones. So only the cheaper way matters.

## Questions that lead there

1. Show `question`. Which cells have a stone too many, and which have none?
2. Why are there always as many spare stones as empty cells?
3. How many moves does one stone need to get from its cell to another? Can anything be in its way?
4. So what do we really have to choose?
5. Would it work to give each empty cell the nearest spare stone left? Show `nearest-first`, then step through it. What did A's choice cost B and C?
6. How could you be sure of the least total, with no cleverness at all? How many pairings is that when one cell holds all nine stones?
7. Send P to A and Q to B, or P to B and Q to A. What is left to do in each case?
8. So which of those two totals is worth keeping?
9. What would you store, then, and for which sets?
10. If the stones go in a fixed order, how does the set alone tell you which stone is next?
11. How can one integer say which cells are filled, and in what order can you go through those integers? Show `filled-sets`, then step through it.
12. Where is the answer at the end?

## Traps

- **Giving each empty cell the nearest spare stone.** Ask: "What does this choice leave for the next cell?" Let them run `nearest-spare-trap`, where it gives 5 and the answer is 3.
- **Pairing the closest stone and cell first.** Ask: "Can a cheap pair force a costly one later?" Let them run `centre-heavy`, where taking the first of equal pairs gives 12 and the answer is 10.
- **Pairing the first stone with the first empty cell, the second with the second.** Ask: "Does reading order say anything about distance?" Let them run `bottom-row-spread`, where it gives 16 and the answer is 12.
- **Letting two cells share one spare stone.** Ask: "Hasn't that stone gone already?" Let them run `two-corner-stacks`, where it gives 10 and the answer is 12.
- **Counting diagonal steps as one move.** Ask: "Does that cell share a side?" Let them run `corner-pile`, where it gives 13 and the answer is 18.
- **Listing a pile as one spare stone.** Ask: "How many stones can leave a cell that holds three?" Let them run `example-2`, where the last set is never reached.
- **Starting every set at 0.** Ask: "What should a set say before any total reaches it?" Let them run `example-4`, where this gives 0.

## Prerequisites

- Manhattan distance: the rows apart plus the columns apart.
- Setting, testing and counting the bits of an integer.
- Filling a table from smaller cases to larger ones.
