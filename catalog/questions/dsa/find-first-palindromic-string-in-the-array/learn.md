## Pattern

A list of strings, where each string gets a yes or no test and the answer is the first one that passes.

## Key insight

A word is a palindrome when its letters match in pairs from the outside in. The first mismatched pair settles the word, so most words are rejected after a few letters.

## Questions that lead there

1. What must be true of the first and last letters of a palindrome?
2. After the outer pair matches, which pair comes next?
3. When can you stop checking a word?
4. Does a word need to be copied or reversed to check it?
5. Once you have found the first palindrome, what should the loop do?

## Traps

- **Matching only the ends.** Ask: "Does abca read the same both ways?" Let them run `ends-match-trap`.
- **Keeping the last match.** Ask what the loop does after it finds one. Let them run `first-of-two-trap`.

## Prerequisites

- Strings and indexing letters by position.
- Looping over a list and returning early.
