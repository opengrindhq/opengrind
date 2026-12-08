## Pattern

Put the values in order, then check one simple rule across neighbours.

## Key insight

Any progression, read from smallest to largest, has equal gaps between neighbours. So one ordering is enough. There is no need to try every arrangement of the numbers.

## Questions that lead there

1. Does the question limit you to the order you are given?
2. If a progression exists, what does it look like when the values run from smallest to largest?
3. Which gap should every other gap be compared with?
4. Why would checking only the two ends not be enough?
5. What is the cost of putting the numbers in order, compared with trying every arrangement?

## Traps

- **Checking the given order.** Ask whether the question lets you rearrange. Let them run `given-order-trap`.
- **Checking only the ends.** Ask what the middle numbers must do. Let them run `span-trap`.

## Prerequisites

- Comparing numbers and their differences.
- Looping over neighbouring pairs in a list.
- Knowing that sorting costs about n log n.
