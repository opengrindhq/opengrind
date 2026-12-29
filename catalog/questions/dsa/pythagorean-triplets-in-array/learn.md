## Pattern

Sort, fix the largest value, then close in on its square with two pointers from opposite ends.

## Key insight

Fix the largest value and add the smallest and the biggest square below it. If the sum is too small, the smallest value has just failed with its best partner, so it can go. If the sum is too big, the biggest value has just failed with its best partner, so that one can go. One sum rules out a whole row or column of pairs.

## Questions that lead there

1. Show `question`. Which of the three values has to be the largest, and what must its square equal?
2. If a value appears twice, does that give you a new triplet? What could you do about repeats before you start?
3. How would you find every triplet with no cleverness at all? Show `every-pair`, then step through it.
4. How many sets of three do 2,000 values have?
5. Fix one largest value. The smaller squares are in order. Which two would you add first, so that the sum tells you the most?
6. That sum is too small. Can the smaller value reach the target with any other partner?
7. And if the sum is too big, which value can go, and why?
8. What happens to the two values when the sum matches? Is the search over for this largest value?
9. Show `close-in`, then step through it. Which cells does each sum rule out, and why do they clear for the next largest value?
10. What would happen if the repeats were still there? Show `found-twice`, then step through it.
11. How many sums can one largest value take?

## Traps

- **Leaving repeated values in.** When both smaller values repeat, or the largest does, the same triplet comes out more than once. Ask where the two ends land after a match. Let them run `repeated-legs`.
- **Moving the wrong end.** A sum that is too small needs a bigger value, so the low end moves. Ask which value has just met its best partner. Let them run `example-1`.
- **Fixing the smallest value instead.** Then moving either end inward shrinks the gap between the two squares, so a miss doesn't say which end to move. Let them run `example-4`.
- **Stopping at the first match.** One largest value can belong to several triplets, as 25 does with 7, 24 and with 15, 20. Let them run `random-row`.
- **Listing in the wrong order.** Going through the smallest value first gives triplets sorted by the smallest, not by the largest. Let them run `increasing`.

## Prerequisites

- Sorting, and removing repeated values with a set.
- Reading a sorted list from both ends.
