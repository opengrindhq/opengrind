## Pattern

A single pass that keeps the two extremes of a list, then one arithmetic check on the result.

## Key insight

The biggest gap between any two values always uses the smallest and the largest value. Once those two are known, the parity of the gap is just the parity of one subtraction.

## Questions that lead there

1. Which two values could ever make the biggest gap?
2. Does the order of the values in the list change any gap?
3. If you fix one value, where should the other value sit to make the gap as big as possible?
4. Once you know the two extremes, how many subtractions do you need?
5. How can you tell from the gap whether it is odd, without printing it?

## Traps

- **Measuring from the first value.** Ask whether the first value must sit at one end of the biggest gap. Let them run `first-element-trap`.
- **Only comparing neighbours.** Ask whether the two values in the biggest gap must be next to each other. Let them run `adjacent-trap`.
- **One value only.** With a single value there is no pair at all. Ask what the gap should be. Let them run `single`.

## Prerequisites

- Reading a list in one pass and keeping running values.
- Knowing that a number is odd when its remainder after dividing by 2 is 1.
