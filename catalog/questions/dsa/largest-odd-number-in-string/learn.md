## Pattern

A greedy scan from the right, which stops at the first digit that settles the answer.

## Key insight

The last digit alone makes a piece odd or even, so one digit settles every piece that ends there. The string has no zero in front, so the longest odd piece is the largest. It runs from the front to the last odd digit.

## Questions that lead there

1. Show `question`. Which pieces of this string are odd? What did you look at to decide?
2. How would you find the largest odd piece with no cleverness at all? Show `every-piece`, then step through it.
3. In the last rows of that grid, what was wasted?
4. Now look down one column. What do all its pieces share? Show `scan` at its start.
5. If that digit is even, how many pieces can you rule out at once? Step through `scan` until it meets an odd digit.
6. In the column that ends at that odd digit, which piece is the largest, and why?
7. Could a piece in a column further left still win? Now show the last step of `scan`.
8. What do you return when the scan meets no odd digit?

## Traps

- **Returning only the odd digit.** Ask: "Is 9 bigger than 13579?" Let them run `ascending-odds`.
- **Cutting at the first odd digit from the left.** Ask whether a later odd digit can end a longer piece. Let them run `best-inside`.
- **Forgetting the empty answer.** Ask what to return when every digit is even. Let them run `all-twos`.
- **Turning the whole string into an integer.** Ask how many digits it can have. Only one digit at a time needs to be a number.

## Prerequisites

- Indexing into a string and slicing it.
- With no leading zeros, the number with more digits is larger.
