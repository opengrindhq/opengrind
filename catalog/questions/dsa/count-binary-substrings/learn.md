## Pattern

Run-length grouping: measure each block of equal digits, then compare each block with the one before it.

## Key insight

A balanced substring changes digit once, at its middle, and takes the same number of digits from each side. So two neighbouring blocks give as many balanced substrings as the shorter one is long.

## Questions that lead there

1. Show `question`. Which substrings of this string count?
2. What shape must a balanced substring have? Why doesn't 1001 count?
3. How would you count them with no cleverness at all? Show `every-substring`, then step through it.
4. How much work is that for 100,000 digits?
5. Look at the substrings that counted. How many times does the digit change inside each one, and where?
6. Show `one-boundary` with only its two blocks. How many digits can a balanced substring take from each side? Then step through it.
7. Which of the two blocks decides how many there are?
8. Can a balanced substring reach into a third block?
9. So what do you have to remember as you read the string? Show `block-by-block`, then step through it.
10. How does the code know that the last block has ended?

## Traps

- **Counting mixed digits.** Ask whether equal counts are enough. Let them run `ungrouped-trap`.
- **Matching far-apart blocks.** Ask what lies between the first and the last block. Let them run `every-run-pair-trap`.
- **Using the longer block.** Ask which side runs out first. Let them run `larger-run-trap`.
- **Forgetting the last block.** Ask what tells the code that a block is over when no digit follows. Let them run `two-equal`.

## Prerequisites

- Reading a string once while keeping a little state.
- Taking the smaller of two numbers.
