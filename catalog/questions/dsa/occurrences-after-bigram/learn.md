## Pattern

Read a sequence of words with a window two words wide, and act when the window matches.

## Key insight

The question is about whole words. Split the text first, then compare neighbours, so a match can never start in the middle of a word.

## Questions that lead there

1. What is a match, in terms of words rather than letters?
2. Once you find `first`, which word must come next, and which word is the answer?
3. What does a pair at the very end of the text look like?
4. Could a match start inside a longer word if you searched the raw text?
5. How many positions have two words after them?
6. How much work does one pass over the words take?

## Traps

- **Matching inside a longer word.** Ask: "Does your search stop at word edges?" Let them run `inside-word-match`.
- **Reading past the end.** Ask what the last index in the loop is, and whether a pair at the end has a third word. Let them run `bigram-at-end`.

## Prerequisites

- Splitting a string into words.
- Indexing a list and checking positions next to each other.
