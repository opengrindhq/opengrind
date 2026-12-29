## Pattern

Run-length grouping: measure the stretches of equal characters, then compare each one only with its neighbour.

## Key insight

A balanced piece that isn't empty crosses one change from zeroes to ones. It takes the same number from each side, so the shorter block caps it.

## Questions that lead there

1. Show `question`. Which pieces of this string are balanced, and which is the longest?
2. How would you find the longest one with no cleverness at all? Show `every-piece`, then step through it.
3. Look at the crossed cells. What do the green ones have in common?
4. Read a balanced piece from left to right. How many times does its character change, and from what to what?
5. Show `one-change` up to the two neighbouring blocks. How far can a piece grow from this change? Step on to check.
6. Which of the two blocks stopped it?
7. So what do you need to know about the string, instead of every piece? Show `blocks`, then step through it.
8. One pair in that run was skipped. Why?
9. Do you need to keep all the blocks, or only the last few numbers?

## Traps

- **Taking the longer block.** Ask how many of the ones have a zero to match them. Let them run `longer-one-run`.
- **Counting the whole string.** Equal counts say nothing about order. Let them run `ones-then-zeroes`.
- **Pairing ones with the zeroes after them.** Ask which character a balanced piece starts with. Let them run `ones-then-zeroes`.
- **Returning the shorter block's length.** That counts only half the piece. Let them run `zero-one`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a best value while looping.
