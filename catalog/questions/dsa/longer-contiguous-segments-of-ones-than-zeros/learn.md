## Pattern

One pass with a running count: the length of the block ending here, and the longest length seen for each character.

## Key insight

A walk that starts inside a block is always shorter than the walk from the block's first character. So one count, which grows on a match and goes back to 1 on a change, measures every block.

## Questions that lead there

1. Show `question`. What is a block here, and which two lengths decide the answer?
2. How would you find those lengths with no cleverness at all? Show `every-start`, then step through it.
3. Look down the columns of the grid. Which characters are read more than once?
4. Could a walk that starts inside a block ever be longer than the walk from its first character?
5. You know the length of the block ending at the last character. What does the next one do to it if it matches? If it differs?
6. Show `one-pass`, then step through it. Why is a row crossed out at each match?
7. Why do we need two longest lengths and not one?
8. When should we compare `run` with the longest length, and what happens to the last block?
9. What is the longest block of a character that never appears?

## Traps

- **Counting totals.** Ask whether more 1s always means a longer block of 1s. Show the picture of the totals, and let them run `totals-not-blocks`.
- **Letting a tie win.** Ask what strictly longer means when both blocks have the same length. Let them run `tie-blocks`.
- **Comparing only when the character changes.** The last block is never counted. Let them run `example-3`, where the character never changes.
- **Starting a new block at 0.** The new character is itself the first of its block. Let them run `single-one`: most other strings hide this mistake, because both lengths come out one too small.

## Prerequisites

- Reading a string one character at a time.
- Keeping the largest value seen so far.
