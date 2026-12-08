## Pattern

Build a valid answer from a fixed shape, then handle the one case the shape gets wrong.

## Key insight

A count is odd exactly when one is left over after pairing letters up. For an odd length, one letter can take the whole string. For an even length, one letter can take all but one slot, and a second letter fills the last slot.

## Questions that lead there

1. What is one valid string for `n = 1`? For `n = 3`?
2. Which letter counts make a valid string, and which do not?
3. Take a length that is even. Can one letter fill it on its own?
4. If one letter cannot, what is the smallest change that gives every letter an odd count?
5. Does your change still give exactly `n` characters?

## Traps

- **One letter for every length.** Ask what the count of that letter is when the length is even. Let them run `even-length-trap`.
- **Splitting an even length into two equal halves.** Ask whether half of the length is odd. For 12 it is 6, which is even. Let them run `twelve`.

## Prerequisites

- Strings and string building.
- Odd and even numbers.
