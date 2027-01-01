## Pattern

A sweep line: write down what changes at each start and end, then add up the changes in position order.

## Key insight

The colors change at every start and every end, and nowhere else. So each covered stretch between two neighbouring ones of these positions is exactly one piece, whatever its sum is.

## Questions that lead there

1. Show `question`. Which colors are on the line between 4 and 6? What comes just after 8?
2. How would you describe the painting with no cleverness at all? Show `every-spot`, then step through it.
3. At spot 4 the sum is the same as before. Why does a new piece start?
4. How many questions does that ask for 20,000 segments on a line of 100,000? How many spots told us something new?
5. At which positions can the colors change? Can they change anywhere else?
6. What does one segment do to the sum at its start, and at its end? Show `write-changes`, then step through it.
7. Box 4 ends at 0. May we throw it away?
8. With the boxes in position order, how do you get the sum of each stretch? Show `walk`, then step through it.
9. The running sum is 0 from 8 to 9. What does that say about the stretch, and why can't some colors be there?
10. What if we joined two pieces that touch whenever their sums match? Show `joined`, then step through it.

## Traps

- **Joining pieces with equal sums.** Ask: "Are the same colors on both sides?" Let them run `same-sum-neighbours`.
- **Dropping a box whose change is 0.** The sum stays, but the colors don't. The test `same-sum-neighbours` catches this too.
- **Keeping bare stretches.** A stretch with sum 0 is not a piece. Let them run `gap-between`.
- **A change that overwrites the one before.** Several segments can start or end at one position, so add to the box. Let them run `identical-ranges`.
- **A 32-bit sum.** Many large colors can mix on one spot. Ask how large the sum can get. The test `random-segments` catches it.

## Prerequisites

- A dictionary from a position to a number, and going through its keys in order.
- A running sum.
- Half-open ranges: `[2, 5)` and `[5, 9)` touch but don't overlap.
