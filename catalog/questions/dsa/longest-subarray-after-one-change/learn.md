## Pattern

Two runs joined by one changed value, found with one left-to-right pass and one right-to-left pass.

## Key insight

The changed value only has to fit between its two neighbours. If the subarray is kept on both sides of it, the left side must be strictly increasing up to the left neighbour, the right side strictly increasing from the right neighbour, and the two neighbours must be at least 2 apart, because a whole number has to fit strictly between them.

## Questions that lead there

1. Take one value away from a subarray. What is left, and when is it already strictly increasing?
2. For each position, how far does an increasing run reach on its left? How far on its right?
3. If the value at a position is changed, which two values must the new one sit between?
4. Can a whole number go strictly between two values 1 apart? Between two values 3 apart?
5. So what must be true of the two neighbours for both runs to join through the changed position?
6. What happens when the changed value is at the very start or the very end of the subarray?

## Traps

- **Joining neighbours one apart.** Ask whether a whole number fits strictly between the two neighbours. Let them run `gap-trap`.
- **Counting bad places in a window.** Ask whether one bad place always means one fix that can really be made. Let them run `window-trap`.
- **Forgetting a single value.** Ask what the answer is for an array with one value. Let them run `single`.
- **Equal values.** Ask whether three equal values can become strictly increasing with one change, and why. Let them run `all-equal`.

## Prerequisites

- A single pass over an array.
- Keeping a running count of a streak, and carrying it from one position to the next.
