## Pattern

Parity: find what the free move can never change, then count the chips on each side of it.

## Key insight

A move of 2 is free and never changes whether a position is odd or even. So all the odd chips gather for free, and so do all the even ones. Each chip that changes sides pays 1, so the answer is the smaller of the two counts.

## Questions that lead there

1. Show `question`. One chip is at 2 and another is at 8. What does it cost to bring them together?
2. Now a chip at 3 and a chip at 8. What does that cost, and why isn't it 5?
3. Can one chip ever have to pay more than 1 to reach a place?
4. How would you find the best meeting place with no cleverness at all? Show `every-target`, then step through it.
5. The rows for 3 and 5 came out the same. What do those two places share?
6. Which positions can the chip at 3 reach for free? Show `two-rows` up to the free moves.
7. What does it cost to change rows? Now show the paid move.
8. So what do you need to know about each row, and which group should move? Show `count-rows`, then step through it.
9. What if one row has no chips at all?

## Traps

- **Charging by distance.** Adding up distances to the middle chip charges for moves that are free. Ask what a chip pays to go from 1 to 5. Let them run `distance-scale-trap`.
- **Meeting at the first chip.** The first chip may be in the smaller group, so the larger group pays. Let them run `minority-first-trap`.
- **Always moving the odd chips.** Returning the odd count is wrong when more chips are odd than even. Let them run `many-duplicates-mixed`.

## Prerequisites

- Telling odd from even with the remainder after dividing by 2.
- Counting items in one pass over an array.
