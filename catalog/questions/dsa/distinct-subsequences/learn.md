## Pattern

Count over prefixes. Read one string letter by letter, and keep a count for each prefix of the other string.

## Key insight

For each prefix of t, keep how many ways it can be spelled so far. A new letter of s that matches the next letter of t adds the count for the shorter prefix to the count for the longer one. Update the longer prefixes first, so the same letter of s is not used twice.

## Questions that lead there

1. Take the last letter of t. Which letters of s could be the one you pick for it?
2. Once you have picked that letter, what is left for the earlier letters of t?
3. If you already knew the number of ways to spell each shorter prefix of t, what would one new letter of s change?
4. When that letter matches, which earlier ways does it extend?
5. In what order must the counts change, so that one letter of s is never used twice?

## Traps

- **Taking the first match.** Ask: "How many ways are there to spell cdc from ccdcdc?" Let them run `greedy-trap`.
- **Overwriting instead of adding.** Ask: "There are two a's in s and one a in t. How many ways are there?" Let them run `double-letter`.
- **Reusing a letter in the same pass.** Ask: "Should the short prefixes or the long ones change first?" Let them run `repeat-pair`.

- **Ignoring case.** Ask: "Does A match a?" Let them run `case-matters`.

## Prerequisites

- Subsequences, and the difference between a subsequence and a substring.
- Filling a table of counts one row at a time.
