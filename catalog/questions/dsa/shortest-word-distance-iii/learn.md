## Pattern

One pass over a list, keeping the latest useful position for each target.

## Key insight

For the closest pair, only the latest place of the other word matters. Walk the list once, and each new place is compared with the latest partner. The one twist is equal words, where the partner is the previous place of the same word.

## Questions that lead there

1. How many pairs of places are there if a word appears 50,000 times?
2. When you reach a place, which earlier place could be its closest partner?
3. Does an earlier partner ever beat the latest one?
4. What changes when word1 and word2 are the same word?
5. What should you remember so that the same-word case still has a previous place to compare with?

## Traps

- **Forgetting equal words.** Ask what the second branch does when both words match. Let them run `equal-words-trap`.
- **Using only the first place.** Ask whether a later place could be closer. Let them run `first-occurrence-trap`.
- **Ignoring the other word's latest place.** Ask which place of the other word to measure against. Let them run `closest-at-ends`.

## Prerequisites

- Looping over a list with indices.
- Keeping a running best value.
