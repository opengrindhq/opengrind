## Pattern

Binary search on a shape rather than on a sorted value: one comparison with a neighbour tells you which side of the answer you are on.

## Key insight

On the rising side, each value is less than the next one. On the falling side, each value is greater than the next one. So a single neighbour test at the middle says which side of the peak the middle is on.

## Questions that lead there

1. Before the peak, what does a value compare with its right neighbour? After the peak?
2. If the middle is on the rising side, where can the peak be?
3. If the middle is on the falling side, can the middle itself be the peak?
4. Which bound should move to the middle, and which should move past it?
5. When do the two bounds meet, and what is the answer then?
6. Could a scan from the left or a test from either end be as good for 100,000 values?

## Traps

- **Throwing away the peak.** Ask: "On the falling side, can the middle be the peak?" Let them run `descent-trap`.
- **Searching only the middle.** Ask: "Can the peak sit near an end of a long mountain?" Let them run `near-edge-long`.

## Prerequisites

- Binary search over a sorted array, with a low and a high bound.
- Comparing a value with its neighbour to tell a rise from a fall.
