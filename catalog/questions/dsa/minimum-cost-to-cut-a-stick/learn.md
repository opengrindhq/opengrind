## Pattern

Interval dynamic programming. Choose which cut goes first in a piece, add the least costs of the two pieces it leaves, and build big pieces from smaller ones.

## Key insight

Whichever cut goes first in a piece, it costs the length of that piece. After it, every other cut is in one side only, so the two sides are separate questions of the same kind. The least cost of the piece is its length plus the smallest sum of its two sides.

## Questions that lead there

1. Show `question`. What does the first cut cost, whichever one it is? What does the second cost?
2. How would you find the cheapest order with no cleverness at all? Show `every-order`, then step through it.
3. Why does starting at 1 cost more than starting at 3?
4. How many orders do ten cuts have? And 100?
5. The first two orders cost the same. What did they share, and why didn't the rest matter?
6. Show `first-cut` with only the whole piece. If the cut at 3 goes first, which pieces are the other two cuts in? Now show the last stage.
7. If you knew the least cost of every smaller piece, how would you work out this one?
8. Where can a piece start and end? How many different pieces can there be?
9. Which pieces can you fill in at once? Show `pieces`, then step through it. Before each step, ask which two cells will be read.
10. Which cell holds the answer, and why is every cell it needs already filled?

## Traps

- **Cutting nearest the middle first.** Ask whether two equal halves always leave the cheapest pieces. Let them run `middle-first-trap`.
- **Making the cuts in the given order.** Ask what the order of the list has to do with the cost. Let them run `given-order-trap`.
- **Forgetting the two ends.** Ask where the first and last pieces start and end, since no cut is at either end of the stick. Let them run `min-size`.
- **Not sorting the cuts.** Ask which cuts are inside the piece between two marks. Let them run `unsorted-list`.
- **Filling the table row by row from the top.** Ask what the top right cell needs. The rows below it must be there first, so go by how many cuts are inside.

## Prerequisites

- Sorting a list.
- Two-dimensional arrays indexed by a start and an end.
- Filling a table from small cases to large ones.
