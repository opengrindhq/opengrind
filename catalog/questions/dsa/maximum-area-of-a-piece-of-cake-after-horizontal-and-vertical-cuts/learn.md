## Pattern

Sort each direction on its own, then scan for the widest gap. Combine the two results at the end.

## Key insight

The horizontal and vertical cuts never interact. A piece is one horizontal strip and one vertical strip, so the biggest piece is the widest strip in each direction multiplied together. Once the cuts are sorted, each strip is the gap between two neighbours, and the edges count as cuts too.

## Questions that lead there

1. How many pieces does the cake break into, and how many strips are there in each direction?
2. If you know the widest horizontal strip and the widest vertical strip, can you name the biggest piece without any other work?
3. What is the width of a strip that touches the edge of the cake?
4. What happens to a gap when two cuts are out of order?
5. Could the product of two strips ever be too big to hold? What does the statement ask you to return?

## Traps

- **Forgetting the far edge.** Ask: "Where does the last strip end?" Let them run `far-edge-trap`.
- **Reading the cuts in the order given.** Ask: "Is the gap between the first two cuts in the list the gap between their neighbours on the cake?" Let them run `unsorted-trap`.
- **Forgetting the modulo.** Ask: "Can the product of two strips be bigger than 10^9 + 7? What does the statement want back?" Let them run `modulo-trap`.

## Prerequisites

- Sorting a list of numbers.
- Taking a remainder after multiplying two large numbers.
