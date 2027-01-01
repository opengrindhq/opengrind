## Pattern

Counting with dynamic programming: place one value at a time, and keep how many orders have each number of inversions.

## Key insight

The value at position `i` makes one inversion with each larger value before it, so it adds between 0 and `i`, each in exactly one way. Each count is then a window of the row before. Where a requirement ends, only its own count stays. Running totals of the old row give any window with one subtraction.

## Questions that lead there

1. Show `question`. Which pairs do the arrows join? How many inversions are there up to each position?
2. How would you count with no cleverness at all? Show `every-order`, then step through it.
3. The order 2, 0, 1 has the right total. Why is it crossed out?
4. How many orders would that check for 300 values?
5. Three values are placed. How many inversions can the next one add? Show `what-it-adds` up to the three values, then the other groups.
6. Do the inversions among the earlier values change?
7. You want 3 inversions after the next value. How many could there have been before it?
8. So which boxes of the row above go into one new box? Show `sums`, then step through it.
9. What happens to a row where a requirement ends? Can an order thrown away there come back?
10. Move one box to the right. Which blue boxes change?
11. How could you get that sum without adding the boxes one by one? Show `window`, then step through it.

## Traps

- **Applying only the last requirement.** Ask: "Can the first two values still be in order?" Let them run `mid-prefix-trap`.
- **Letting a position add one too many.** Ask how many inversions the very first value can make. Let them run `three-reversed`.
- **Trying every permutation.** Ask how many orders 12 values have. Let them run `count-at-limit`.
- **Going negative after the subtraction.** Outside Python, this can happen because the running totals are reduced. Ask which of the two totals is larger then. Let them run `count-at-limit`.

## Prerequisites

- What a permutation is, and counting the inversions in one.
- Building a count from a smaller one.
- Prefix sums over an array.
- Taking a remainder after adding and subtracting.
