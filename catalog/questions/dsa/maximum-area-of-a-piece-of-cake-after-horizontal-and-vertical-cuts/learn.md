## Pattern

Sort the positions in each direction, then compare neighbours to find the largest gap.

## Key insight

Every piece is where a strip across meets a strip down, and every such pair meets. So the largest piece is the tallest strip times the widest strip, each found on its own. Once the cuts and both edges are sorted, each strip is the gap between two neighbours.

## Questions that lead there

1. Show `question`. Pick any piece. Which cuts or edges decide its height, and which decide its width?
2. If you move a cut that runs down, does the height of any piece change?
3. So how would you find the largest piece without measuring every piece? Show `two-strips`, then step through it.
4. Do the tallest strip and the widest strip always cross? Why?
5. Now take only the cuts across. For a strip that ends at one cut, how do you find where it starts? Show `scan`, then step through it.
6. How many positions does that read for 100,000 cuts?
7. What could you do to the list so that the start of each strip is easy to find? Show `walk`, then step through it.
8. Where does the last strip end? Is that position in your list?
9. How large can the area get, and when do you take the remainder?

## Traps

- **Forgetting the far edge.** Ask: "Where does the last strip end?" Let them run `far-edge-trap`.
- **Reading the cuts in the order given.** Ask: "Are the first two cuts in the list next to each other on the cake?" Let them run `unsorted-trap`.
- **Forgetting the remainder.** Ask: "How large can the area get, and what does the question want back?" Let them run `modulo-trap`.

## Prerequisites

- Sorting a list of numbers.
- Multiplying in 64 bits and taking a remainder.
