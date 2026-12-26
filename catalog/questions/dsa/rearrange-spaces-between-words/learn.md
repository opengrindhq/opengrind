## Pattern

Count first, then build the new string from the counts.

## Key insight

Every gap has the same size, so three facts fix the whole line: the words in order, the number of spaces and the number of gaps. Sharing the spaces over the gaps gives the size of each gap, and what is left goes at the end.

## Questions that lead there

1. Show `question`. What is the same in the text and in the line to return? What changes?
2. Could you try a gap of 1 space, then 2, then 3? How many lines would you write before you find the size?
3. Does it matter where each space stood in the text? What do you need to know about the spaces?
4. How many gaps do 4 words make?
5. Show `share-out`, then step through it. At the step where the spaces are handed out, why can't every gap get one more space?
6. Can there ever be as many leftover spaces as gaps? What would you do with them?
7. Where do the leftover spaces go? Show `where-leftover`, then step through it. Which mistake does checking the length find, and which does it miss?
8. How many gaps does one word make? Show `one-word`, then step through it.

## Traps

- **Dropping the leftover spaces.** Ask: "How long must the new line be?" Let them run `uneven-split`.
- **Writing the leftover spaces in front.** Ask: "Which character should the new line start with?" Let them run `uneven-split`.
- **Sharing over the words instead of the gaps.** Ask: "How many places are there between 4 words?" Let them run `example-1`.
- **One word.** Ask: "How many gaps are there to share the spaces over?" Let them run `lone-word-padded`.

## Prerequisites

- Splitting a string into words, and joining words into a string.
- Whole-number division and its remainder.
