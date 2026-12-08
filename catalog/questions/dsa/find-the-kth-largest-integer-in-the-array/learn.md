## Pattern

Sort with a rule that matches the problem's meaning of "larger". The values are text, so the rule has to be written by hand.

## Key insight

Written as digits without leading zeros, a longer string is a larger number. Strings of equal length compare exactly like text. Once that order is in place, the k-th largest is one lookup in the sorted list.

## Questions that lead there

1. Why might turning every string into an integer fail here?
2. Which is larger, "9" or "10"? Which is larger, "99" or "100"?
3. When two strings have the same length, what decides between them?
4. In a list sorted from largest to smallest, which position holds the k-th largest?
5. How should a value that appears twice be counted?
6. What is special about the string "0"?

## Traps

- **Comparing as text.** Ask: "Where does "9" land when you sort the strings as plain text?" Let them run `longer-wins`.
- **Ignoring the order within a length.** Ask: "What happens to strings of the same length if the sort keeps their input order?" Let them run `same-length-trap`.
- **Dropping repeats.** Ask: "If the top value appears twice, which place does the second copy take?" Let them run `repeats-count`.

## Prerequisites

- Sorting with a custom comparison.
- Reading digit strings as values.
