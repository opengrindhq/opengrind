## Pattern

Two lists compared position by position, where a difference is allowed when the two words are listed together.

## Key insight

Similar words are listed pairs, read in either order. Similarity does not pass through a third word.

## Questions that lead there

- Which positions in the two sentences need checking at all?
- If a pair is listed one way round, does the reverse also count?
- If a word matches one word and that word matches a third, does the first match the third?

## Traps

- `reverse-pair` breaks a solution that stores each pair in one direction only.
- `chain-of-two` breaks a solution that follows chains of pairs.
- `case-sensitive` breaks a solution that ignores letter case, where Cat and cat are different words.
- `length-mismatch` has sentences of different lengths.

## Prerequisites

- Sets of strings.
- Comparing two lists position by position.
