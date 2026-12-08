## Pattern

Skip whole blocks of a known size, then work inside the one the answer falls in.

## Key insight

The numbers with the same digit count fill a block of known size, and each one adds the same number of digits. So the block the position falls in can be found by subtracting block sizes, and the exact number and digit come from division and remainder.

## Questions that lead there

1. Write out the first twenty digits. Where do the one-digit numbers stop?
2. How many numbers have two digits? How many positions do they take?
3. Is there a way to tell which block a position falls in without counting digit by digit?
4. Once you know the block, how many digits does each number in it add?
5. Inside the block, which number holds a given position, and which of its digits is it?
6. Why must the position be counted from the start of the block and not the start of the stream?

## Traps

- **Forgetting the skipped digits.** Ask what the position means after you pass the one-digit block. Let them run `twelve`.
- **Counting zero.** Ask which number the stream begins with. Let them run `nineteen`.
- **Off by one at the end of a block.** Ask which number holds position 9, and which holds position 189. Let them run `nine` and `end-of-ninety-nines`.

## Prerequisites

- Integer division and remainder, and how they split a position into a number and a digit.
- Powers of ten, and how many numbers have each digit count.
- Converting a number to text to read one digit.
