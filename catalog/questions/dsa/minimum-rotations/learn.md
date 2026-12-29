## Pattern

Lay the string over its own rotations, and find the first one that can agree with a prefix table (the prefix function of KMP).

## Key insight

Before the letters that went round, a rotated string is just the end of `s` lying under its start. The longest border gives the first rotation where those agree: `n - border`. It restores the whole string only when it divides the length. Otherwise the answer is `n`.

## Questions that lead there

1. Show `question`. What has one rotation done, and what are we waiting for?
2. Why does the search always end by `n` rotations?
3. How would you find the fewest with no cleverness at all? Show `every-rotation`, then step through it.
4. Which strings make this slow? Think of a long run of one letter with a different letter at the end.
5. Look at one row and leave out the orange letters. Which part of the string is the rest, and which part does it lie under?
6. So if those agree, what is true of the start and the end of the string? That piece is a border.
7. Which border goes with the fewest rotations, the longest or the shortest?
8. Suppose two letters of a row agreed and the third differs. What do you already know about those two?
9. Show `one-walk`, then step through it. Stop when the first letter turns blue. Why isn't it read again, and why can the row above it be skipped?
10. The front agrees. What about the orange letters? Show `cut-block`, then step through it.
11. When is a block that goes round to the end sure to land in line?
12. If the shortest move doesn't divide the length, could a longer one below `n` still work?

## Traps

- **Forgetting the division.** Ask what happens to the letters that went round. Let them run `period-not-divisor`: the code returns 3 for eight letters.
- **Returning the border.** Ask how far the string moved to leave that border. The first example hides this slip, because both are 4. Let them run `block-of-three`.
- **Starting over after a mismatch.** Ask which of the letters that agreed can be kept. Let them run `example-4`.
- **Counting no rotation at all.** A search that starts at 0 always finds the string at once. Let them run `single-letter`.

## Prerequisites

- Comparing two strings letter by letter.
- Wrapping an index round the end of a string with a remainder.
- Reading a value from an array that the same loop is filling.
