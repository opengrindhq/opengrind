## Pattern

A loop has two ways between any two points. Measure one way, then get the other from the whole.

## Key insight

The two ways together cover the whole loop once. So one way plus the other way equals the total, and the other way never has to be walked.

## Questions that lead there

1. Draw the loop with five roads. How many roads are on each way between two stops?
2. What is the sum of the two ways together?
3. If you know one way, how do you get the other?
4. What happens when the start comes after the destination?
5. Can one pass over the roads give you both sums?

## Traps

- **Only driving forward.** Ask what happens when the forward route is the long one. Let them run `reverse-order`.
- **Assuming the start comes first.** Ask what the slice from the start up to the destination holds when the start is larger. Let them run `adjacent-backward`.
- **Mishandling a tie.** When the two ways are equal, either one is the answer. Ask them to check `wide-tie` by hand.

## Prerequisites

- Summing a range of an array.
- Taking the smaller of two values.
