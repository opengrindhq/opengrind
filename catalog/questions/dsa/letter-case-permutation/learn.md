## Pattern

Each position has a small set of choices, and you need every combination of them.

## Key insight

A letter has two choices and a digit has one. Build the answers one character at a time: each letter doubles the list, and each digit leaves it alone. Every combination appears once.

## Questions that lead there

1. Which characters have a choice to make, and which don't?
2. If the string has three letters, how many answers should there be?
3. What happens to the answers you already have when the next character is a letter?
4. What happens to them when the next character is a digit?
5. Could a digit ever be dropped from an answer?
6. How do you know every combination is included exactly once?

## Traps

- **Dropping strings with digits.** Ask what a digit should do to a string. Let them run `digits-only`.
- **Only flipping the whole string.** Ask whether the first letter can be upper case while the last is lower case. Let them run `mixed-trio`.

## Prerequisites

- Lists, string building and a single loop.
- Counting combinations: each independent choice multiplies the total.
