## Pattern

Keep every stored sentence with its count, and on each character return the best matches for the text typed so far.

## Key insight

Each new character only narrows the matches, and the answer is always the best three by count, then by alphabetical order. With these limits, collecting the matches and sorting them on each character is fast enough.

## Questions that lead there

1. When a character arrives, which stored sentences could still match?
2. What does a finished text do to the counts?
3. If two sentences have the same count, which one comes first?
4. How many matches can you return, and which ones?

## Traps

- **Breaking ties by insertion order.** Equal counts must come out alphabetically. Let them run `tie-needs-text-order`.
- **Resetting a finished text to one.** A text that is typed again adds to its count. Let them run `hash-adds-count`.
- **Returning every match.** Only the best three go back. Let them run `four-matches`.

## Prerequisites

- A map from strings to counts, and how to iterate over it.
- Sorting with a custom key or comparator that uses two fields, the count first and the text second.
- Checking whether one string starts with another.
