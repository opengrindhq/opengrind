## Pattern

A window of fixed piece count moves along the text, with a count of each piece inside it. The text is split into groups by offset first, so each group is one window.

## Key insight

Every word has the same length, so every start index cuts the text at one of a few fixed places. Starts that cut the same way can share one window that slides forward, dropping pieces it no longer needs.

## Questions that lead there

1. How many characters does a run that uses every word once take?
2. If you start at index 0 and cut the text every 2 characters, what do the pieces look like?
3. Does a start at index 1 cut the text in the same places as a start at index 0? What about index 2?
4. When the window moves one piece forward, which piece leaves and which one arrives?
5. What makes a window too big, and how do you fix it without starting over?

## Traps

- **Distinct words only.** Ask whether a word that is needed twice can match once. Let them run `repeated-word-trap`.
- **The last start.** Ask what the last possible start index is in a text of a given length. Let them run `match-at-end`.
- **Only starts at multiples of the word length.** Ask whether a run can begin in the middle of what would be a piece from index 0. Let them run `odd-start`.
- **Emptying the window on a repeated word.** Ask which pieces in the window are still useful after a repeat. Let them run `repeat-keeps-tail`.

## Prerequisites

- Sliding windows over a list.
- Counting items with a map, and removing an item from a count.
