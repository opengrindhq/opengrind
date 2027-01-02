## Pattern

XOR over a long run of numbers in a row: find the blocks that cancel, then work out only what is left at the end.

## Key insight

Four numbers in a row that start at a multiple of 4 always XOR to 0. So only the numbers after the last full block count, and there are at most three of them. The remainder `n % 4` says how the list ends, and each of the four endings has its own short answer.

## Questions that lead there

1. Show `question`. Which columns have an odd number of 1s? So what is the XOR?
2. How would you get the answer straight from the rule? Show `one-at-a-time`, then step through it.
3. What happened to `result` at 3? How many steps would this take for a billion?
4. What decides whether a column of the XOR is 0 or 1?
5. Show `one-block`. Before each step, ask how many 1s the next columns hold.
6. Would the same thing happen to the four numbers from 400 to 403? Why?
7. Show `rows-to-ten`. Why may we put a 0 in front? Step through it, and ask which rows still count.
8. The last row can hold one, two, three or four numbers. How can you tell which from `n`?
9. Show `where-it-stops`. Before each step, ask what is left and what to return.
10. What should the code return for `n = 4`? Show `stops-at-four`, then step through it.

## Traps

- **Returning 0 for a multiple of 4.** Ask which number made the last block full, and where n stands. Let them run `multiple-of-four-trap`.
- **Returning n when the remainder is 2.** Ask what the two numbers before n leave behind. Let them run `two`, where this gives 2 and the answer is 3.
- **Walking the whole list.** Ask how many steps the largest n needs. In Python, `limit` runs out of time. A compiled language may still pass, so ask for the count either way.

## Prerequisites

- Binary numbers and the bitwise XOR.
- The remainder operator, `%`.
