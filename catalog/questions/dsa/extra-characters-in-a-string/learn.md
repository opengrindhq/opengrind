## Pattern

Build the answer for the whole string from the answers for its shorter prefixes, where each step asks one question about the last piece.

## Key insight

The best answer for a prefix only depends on the best answers for shorter prefixes. So each prefix is worked out once, from the cheapest of its few choices, and the rest of the work reuses those answers.

## Questions that lead there

1. How many ways are there to split a 50-letter string into pieces? Could you try all of them?
2. Suppose you knew the fewest leftover letters for every shorter prefix. How would you get the answer for the next prefix?
3. For a prefix, what are the choices for its last letter?
4. If a word ends at the current position, what does the rest of the split before it look like?
5. In what order do you fill in the answers, so each one is ready when you need it?

## Traps

- **Taking the longest word.** Ask: "What if a shorter first word leaves nothing over?" Let them run `overlap-trap`.
- **Counting overlapping matches.** Ask: "Can two overlapping words both be pieces of one split?" Let them run `coverage-trap`.
- **No word matches.** Ask what the answer is when no word matches anywhere. Let them run `nothing-matches`.

## Prerequisites

- Substring checks against a set of words.
- Filling in a table from the start, where each entry uses earlier entries.
- Counting the cheapest of a few options.
