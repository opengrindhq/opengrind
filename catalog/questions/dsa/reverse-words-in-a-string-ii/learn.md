## Pattern

Reverse the whole thing, then reverse each piece back into shape.

## Key insight

Reversing the whole list puts the words in the right order, but each word comes out backwards. A second reversal of each word, found by the spaces, fixes the letters. Every character moves twice, and no extra list is needed.

## Questions that lead there

1. What does reversing the whole list do to the order of the words? What does it do to the letters inside one word?
2. If you could reverse each word on its own, what would fix the letters?
3. How do you find where one word stops and the next begins?
4. What ends the last word, which has no space after it?

## Traps

- **Leaving the last word backwards.** Ask what ends the last word. Let them run `trap-last-word-not-reversed`.
- **Moving the spaces.** Ask whether a space should move when its word is reversed. Let them run `typical-three-words`.
- **Reversing a lone word.** Ask what a single word should look like after the order of the words flips. Let them run `edge-single-word`.

## Prerequisites

- Swapping characters in a list in place.
- Scanning a list for separators and tracking where a piece starts.
