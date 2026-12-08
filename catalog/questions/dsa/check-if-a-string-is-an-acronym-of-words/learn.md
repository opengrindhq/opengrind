## Pattern

Compare two sequences position by position, after checking that they have the same length.

## Key insight

An acronym has one letter for each word, in order. So the target is an acronym only when it has exactly one letter per word and each letter is that word's first letter.

## Questions that lead there

1. How many letters does the target need for this list of words?
2. What happens when the target is longer or shorter than the list?
3. Which letter of each word goes into the target?
4. If you check position by position, what is left to check at the end?

## Traps

- **Letters in another order.** Ask whether the order matters. Let them run `shuffled-letters`.
- **Last letters.** Ask which letter of each word the acronym uses. Let them run `last-letters`.

## Prerequisites

- Strings and indexing.
- Looping over two sequences together.
