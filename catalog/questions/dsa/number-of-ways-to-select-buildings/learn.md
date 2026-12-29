## Pattern

Count groups of three by fixing the one in the middle, then multiplying the choices on each side. Prefix counts give both numbers in one walk.

## Key insight

The middle building's type decides what both ends must be. The end before and the end after are chosen freely, so the good picks around one middle are a product of two counts. The answer is the sum over all middles.

## Questions that lead there

1. Show `question`. Why is the first pick good and the second not? Do the three buildings have to be neighbours?
2. How would you count the good picks with no cleverness at all? Show `every-pick`, then step through it.
3. How many picks would 100,000 buildings make?
4. Show `one-middle` with only the street. Building 2 is a 1. What must stand before it, and what must stand after it?
5. Does the choice before change the choice after? Now show the grid of pairs.
6. How could you get the number of good picks in that grid without listing them?
7. What changes when the middle building is a 0?
8. You know how many zeros the street has, and how many you have passed. How many are still ahead?
9. Show `each-middle`, then step through it. Why do the first two buildings add nothing? Why does the last one?
10. Could one pick be counted in two different turns?

## Traps

- **Counting zeros around every middle.** Ask: "With a zero in the middle, what do two zeros around it read?" Let them run `alternating-trap`.
- **Multiplying by the total, not by what is ahead.** Ask: "Can a building you have already passed be the last one of the pick?" Let them run `wide-gaps`.
- **Checking only three neighbours.** Ask: "Must the three buildings stand side by side?" Let them run `wide-gaps` again.
- **Counting only one of the two patterns.** Ask: "Which good picks have a zero in the middle?" Let them run `alternating-trap` again.
- **A 32-bit answer.** Ask: "One office with about 50,000 restaurants on each side: how many good picks?" Let them run `one-zero-max`.

## Prerequisites

- A single pass over a string, keeping a count.
- Multiplying the number of choices when one choice doesn't affect the other.
