## Pattern

Find the shortest piece that repeats the whole string, using the string's own start and end to find it.

## Key insight

If the string is made of copies of a block, the string matches itself when shifted by the block's length. So the longest part that is both a start and an end of the string tells you the block. Subtract it from the length, and check that the result divides the length.

## Questions that lead there

1. If the string is one block repeated, what happens when you shift it by one block?
2. Which shifts of the string can match the string itself?
3. What is the longest start that is also an end? What does it measure?
4. Once you have that length, how do you get the block length?
5. What must be true about the block length compared with the string length?
6. How would you compute those lengths for every prefix in one pass?

## Traps

- **Checking only two halves.** Ask: "What if the block repeats three times?" Let them run `three-copies`.
- **Searching the doubled string from the start.** Ask: "Where does the original string appear inside its own double, and does that prove anything?" Let them run `near-miss-block`.

## Prerequisites

- Substrings and prefixes.
- Integer division and remainders.
- Following a loop that reuses earlier results.
