## Pattern

Reverse the whole list, then reverse each word back.

## Key insight

Reversing the whole list puts every word in its right place, with its letters backwards. A second reversal inside each word fixes its letters. Both only swap characters, so no second list is needed.

## Questions that lead there

1. Show `question`. What changes between the two lists, and what stays the same?
2. Why can't the first and last words simply trade places?
3. How would you do it if a second list were allowed? Show `copy-out`, then step through it. What does the second list cost?
4. Which rearrangement of a stretch of characters can you do with swaps alone?
5. Do that to the whole list. What is right now, and what is wrong? Show `two-rounds` up to its first step.
6. What would put one word's letters back in order without moving the word? Now step through the rest of `two-rounds`.
7. In code, how do you know where a word starts and ends? Show `find-words`, then step through it.
8. What ends the last word?
9. How many times can one character be swapped, at most?

## Traps

- **Leaving the last word backwards.** Ask what tells the loop that the last word is over. Let them run `trap-last-word-not-reversed`.
- **Moving a space with its word.** Ask where the space goes if the reversed stretch includes it. Let them run `typical-three-words`.
- **Skipping the first reversal.** Ask what reversing only the words does to a list with one word. Let them run `edge-single-word`.

## Prerequisites

- Swapping two items of a list in place.
- Reversing a list with two positions that move toward each other.
- Scanning a list while remembering where a piece started.
