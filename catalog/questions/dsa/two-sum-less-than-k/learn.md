## Pattern

A pair of numbers with a total in a range. Sort the list, then narrow the search from both ends.

## Key insight

Once the numbers are in order, a pair that goes over the limit tells you to shrink the large end, and a pair that fits is the best possible for that small number. Each step throws one candidate away for good.

## Questions that lead there

1. How many pairs are there for 100 numbers? Is checking them all acceptable?
2. If the list were sorted, what does a total that is too big tell you about the large number?
3. What about a total that fits? What can you say about the small number paired with the large one?
4. Which end should move when a total fits, and which should move when it does not?
5. Could a better total still be found after you record one that fits? How would you know?
6. What does the limit mean for a total equal to it?

## Traps

- **Stopping at the first fit** (`first-fit-trap`). Ask whether a later pair could give a bigger total that still fits.
- **Equal to the limit** (`sum-equals-k`). Ask: "The statement says below. Does exactly equal count?"
- **No pair at all** (`one-number`). With one number there is no pair, so the answer is minus one.

## Prerequisites

- Sorting a list of numbers.
- Two pointers that move toward each other.
- Keeping a running best value.
