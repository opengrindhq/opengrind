## Pattern

Comparing two collections by how often each item appears, not by where it appears.

## Key insight

Two words match when, for every letter, the first word and the second word use it the same number of times. A running net count per letter reaches zero exactly when they match.

## Questions that lead there

1. What must be true for two words to be anagrams, apart from order?
2. If you only knew which letters appear, would you know their counts?
3. How could you keep track of how many times each letter appears?
4. What would the tally look like after you went through the first word and then the second?
5. What does it mean when a tally is not zero at the end?

## Traps

- **Comparing only which letters appear.** Ask whether two words that use the same letters must also use each letter the same number of times. Let them run `same-letters-diff-counts`.
- **Missing the last letter.** Ask which letters the loop visits, and whether the last letter is counted. Let them run `last-letter-matters`.

## Prerequisites

- Strings and reading them letter by letter.
- A list or map used as a tally.
