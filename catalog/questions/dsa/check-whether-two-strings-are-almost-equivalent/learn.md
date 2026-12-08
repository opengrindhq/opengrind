## Pattern

Count items on each side, then compare the counts.

## Key insight

The gap between two counts is the same as one count minus the other. A single signed tally per letter therefore holds everything the comparison needs.

## Questions that lead there

1. What number do you need for each letter, from each word?
2. Do you need both numbers, or only their difference?
3. Which letters must be compared, and how do you make sure none is skipped?
4. What exact gap is allowed, and does that include the limit itself?

## Traps

- **Strict comparison.** Ask whether a gap of exactly three is allowed. Let them run `exact-limit`.
- **Letters from one word only.** Ask whether a letter present only in the second word has a gap. Let them run `unseen-letters`.
- **Equal words.** Two identical words must always be close. Let them run `same-word`.

## Prerequisites

- Counting items with an array indexed by letter.
- Using absolute values to compare a signed difference with a limit.
