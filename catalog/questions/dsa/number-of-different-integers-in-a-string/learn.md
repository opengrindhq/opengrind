## Pattern

Scan the string into tokens, normalise each token, and count the distinct results with a set.

## Key insight

A run of digits is one integer, and two runs are the same integer when they match after leading zeros are removed. A set counts each normalised value once.

## Questions that lead there

1. Which characters end one run of digits and start the next?
2. Does 007 name the same integer as 7? What does that mean for comparing the runs?
3. If a run is all zeros, what should it become?
4. What does the question count: runs, or different integers?
5. How do you know you have read a whole run, and not just part of it?

## Traps

- **Comparing the raw runs.** Ask whether 007 and 7 are different integers. Let them run `trap-leading-zeros`.
- **Counting runs instead of integers.** Ask what repeats should do to the count. Let them run `repeat-runs`.
- **Dropping every zero.** Ask whether 10 and 1 are the same integer. Let them run `inner-zeros`.
- **Forgetting the run at the end.** A word can end on a digit with no letter after it. Let them run `one-digit`.

## Prerequisites

- Scanning a string with an index.
- Sets, and why they keep each value once.
