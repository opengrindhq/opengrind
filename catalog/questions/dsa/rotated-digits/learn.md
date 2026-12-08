## Pattern

Sort each item into its parts, then count the items that pass every check.

## Key insight

Each digit has a fixed fate after a turn: it turns into itself, it turns into another digit, or it can't turn at all. A whole number is good when no digit is stuck and at least one digit changes. That is a test on one number at a time, so the answer is a plain count over the range.

## Questions that lead there

1. Which digits look the same after a turn? Which swap with another digit? Which can't turn at all?
2. If one digit can't turn, what happens to the whole number?
3. If one digit changes but the last one doesn't, does the number still count?
4. How many digits can a number up to 10,000 have?
5. So what must you check for each number, and how many numbers are there?

## Traps

- **Counting a number that has a turning digit and a stuck digit.** Ask: "What happens to 23 after the turn?" Let them run `twenty-three-trap`.
- **Checking only the last digit for a change.** Ask: "Which digit of 21 changes?" Let them run `twenty-one-trap`.

## Prerequisites

- Reading the digits of a number with division and remainder.
- Turning a set of rules into a yes or no for each item.
