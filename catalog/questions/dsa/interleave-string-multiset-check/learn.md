## Pattern

Compare two bags of letters. Two strings match in this sense when every letter appears the same number of times in each.

## Key insight

If you add one for each letter of `a` and `b`, and take one away for each letter of `c`, a missing letter leaves a positive count and an extra letter leaves a negative count. Only when every count is zero do the letters match exactly, in any order.

## Questions that lead there

1. Does the order of the letters in `c` matter at all?
2. If `c` were missing one letter, how would that show up in your totals?
3. If `c` had one extra letter, how would that show up?
4. Can you track both of those cases with one list of totals?
5. What should every total be at the end when the letters match?

## Traps

- **Only comparing lengths.** Ask: "Two different strings can have the same length. What else must match?" Let them run `length-trap`.
- **Only checking which letters appear.** Ask whether a letter used twice in the first string must also appear twice in the third. Let them run `counts-trap`.
- **Rejecting a copy of the first two strings joined.** Ask whether the statement says the order must change. Let them run `exact-copy-trap`.
- **Only looking for totals below zero.** Ask what happens to a letter that the third string never uses. Let them run `missing-tail`.

## Prerequisites

- Arrays indexed by a number.
- Characters as numeric codes, and subtracting a base code to get an index.
