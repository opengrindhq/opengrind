## Pattern

A search over the letters still missing, where each choice cuts one sticker. Many routes leave the same letters, so each set of missing letters is solved once and its answer is kept.

## Key insight

Some sticker in any answer must supply the first missing letter, and order doesn't matter, so only stickers with that letter need trying. The answer for the letters left depends only on those letters, not on what was cut before, so it can be kept and read again.

## Questions that lead there

1. Show `question`. What happens to the letters you cut but don't need?
2. Would you take the sticker that covers the most missing letters? Show `greedy`, then step through it. What did the first pick leave behind?
3. So more than one sticker must be tried. Look at the first missing letter. Which stickers could supply it? Why is it safe to skip the others?
4. After you cut one, what question is left?
5. Show `tries`, then step through it. How does a box get its answer from the boxes under it?
6. What if no sticker has the first missing letter? Show `stuck`, then step through it. What must you not do with that `-1`?
7. Go back to `tries`. Which letters come up more than once? Does their answer depend on how we got there?
8. What could you keep? Show `memo`, then step through it. Why does the orange box have nothing under it?
9. Why write the letters left in sorted order?
10. How many different sets of missing letters can a 15-letter target have?

## Traps

- **Taking the sticker that covers the most.** Ask: "After that pick, what is still missing, and how many stickers does that need?" Let them run `greedy-trap`.
- **Taking the first sticker that helps.** Ask whether a later sticker could do the whole job. Let them run `first-useful-trap`.
- **Using each sticker once.** Ask how many copies of a type you have. Let them run `reuse-needed`.
- **Adding one to a -1.** Ask what a count of one more than "impossible" would mean. Let them run `missing-letter`.
- **Searching with nothing kept.** Ask how often the same missing letters come back on a 15-letter target. Let them run `random-mix`.

## Prerequisites

- A function that calls itself on a smaller part of its input.
- Counting letters with a map or an array of 26 counts.
- A map from a string to an answer.
