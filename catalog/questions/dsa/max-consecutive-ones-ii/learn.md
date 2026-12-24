## Pattern

Sliding window: keep the longest stretch with at most one zero as its right end moves along the list.

## Key insight

Choosing which zero to flip is the same as finding the longest stretch with at most one zero. When a second zero comes in, every start up to the older zero is finished. The left end moves just past that zero and never goes back.

## Questions that lead there

1. Show `question`. Pick any stretch. What tells you whether one flip can make it all ones?
2. So what are we looking for, without choosing a zero at all?
3. How would you find it with no cleverness? Show `every-start`, then step through it.
4. The walk from 0 stops at its second zero. Why is there no need to try longer stretches from 0?
5. Which boxes do the later walks count again?
6. Now a second zero joins a window. Which end can fix it, and how far must that end move? Show `window`, then step through it.
7. Could the left end ever need to go back?
8. Once one zero is left, why is the window the longest stretch that ends here?
9. Why not just start again at the second zero? Show `restart`, then step through it.
10. There is a loop inside a loop. How many moves does each end make in total?

## Traps

- **Starting again at the second zero.** Ask: "Which ones sit between the two zeros, and did they have to go?" Let them run `edge-restart-trap`.
- **Ignoring the flip.** Ask: "What could you do with a single zero between two runs?" Let them run `edge-single-zero-between`.
- **Recording the length too early.** Ask: "How many zeros are in the window at the moment you measure it?" Let them run `example-1`.
- **Lowering the zero count for a one.** Ask: "The left end just passed a one. What happens to the zero count?" Let them run `example-4`.
- **Trying every start.** It gives the right answer too slowly. Ask: "How many times is a long run of ones counted?" Let them run `large-all-ones`.

## Prerequisites

- Walking a list with two indices.
- Counting matching items while moving through a list.
