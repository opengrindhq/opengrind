## Pattern

Compare two sequences position by position in one pass, after checking that they have the same length.

## Key insight

Each word gives exactly one letter, and its position in the list says where that letter goes. So the word at position `i` needs one comparison, with the letter at position `i` of the target. If the lengths match too, no letter is missing or left over.

## Questions that lead there

1. Show `question`. What do the first letters of these words spell? Is that the target?
2. You could build that string and compare it with the target. What does it cost to store?
3. Look at the third word, `on`. Which letter of the target is the only one it can give?
4. So how many comparisons does each word need? Show `in-order`, then step through it.
5. What do the grey letters have to do with the answer?
6. One row doesn't match. Can a later word repair it?
7. What if the target has more letters than there are words? Show `leftover`, then step through it.
8. What if it has fewer letters than there are words?
9. Is it enough that every letter of the target starts some word? Show `any-order`, then step through it.

## Traps

- **Letters in another order.** Ask: "Does it matter which word a letter comes from?" Let them run `shuffled-letters`.
- **A letter left over.** Ask: "Which word gives the last letter?" Let them run `extra-letter`.
- **A word left over.** Ask: "Was every word compared?" Let them run `short-target`. A check that stops when either runs out says true here. A loop over the words with no length check reads past the end of the target.
- **The last letter of each word.** Ask: "Which end of the word does the acronym use?" Let them run `last-letters`.

## Prerequisites

- Strings, and reading one letter by its position.
- A loop that uses the same position in two sequences.
