## Pattern

Generate every valid string of a fixed length, where the characters must match in pairs.

## Key insight

The number reads the same turned around, so the digits come in mirror pairs. Choose a pair at a time from the outside, and each choice gives valid digits at both ends. The only extra rules are the leading zero and the middle digit.

## Questions that lead there

1. How many numbers with 14 digits are there to check one by one?
2. If you turn a number around, which place does each digit move to?
3. So what decides the two digits of a mirror pair together?
4. Which digits can start a number, and which can sit alone in the middle?
5. What happens to the pair count when the length is odd?

## Traps

- **Leading zero.** Ask what the first digit of a number may be. Let them run `four-digit-zeros-trap`.
- **Middle digit.** Ask which digits still read the same turned around, on their own. Let them run `odd-middle-trap`.
- **Length 1.** The number 0 is allowed alone, but not as the start of a longer number. Ask whether a two-digit number can start with 0. Let them run `one-digit`.

## Prerequisites

- Building lists of strings by extending each item.
- Pairing positions in a string from both ends.
