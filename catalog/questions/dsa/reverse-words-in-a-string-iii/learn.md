## Pattern

Two ends walking toward each other, once per word, where the spaces mark each word's edges.

## Key insight

Reversing a word is a swap of letters from its two ends inward. Spaces mark where each word starts and stops, so a single pass over the line can reverse every word in turn without building new strings.

## Questions that lead there

1. If you had only one word, how would you reverse it with the fewest moves?
2. Which pair of letters should swap first?
3. How do you know where a word starts and where it stops?
4. What should happen to the space between two words?
5. Does the order of the words change when you reverse each one?

## Traps

- **Reversing the whole line.** Ask: "Where does the last word end up?" Let them run `two-words-plain`.
- **Treating punctuation or digits as a word break.** Ask: "Does the dash belong to the word it sits in?" Let them run `dash-and-digits`.

## Prerequisites

- Indexes into a string or a list of characters.
- Swapping two values through a temporary variable.
