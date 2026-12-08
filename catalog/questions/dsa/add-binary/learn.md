## Pattern

Adding two numbers digit by digit, where one value crosses from each column into the next.

## Key insight

A column only needs the carry from the column to its right, one bit. Everything else about the answer is the digits in that column.

## Questions that lead there

1. What happens in a column where both digits are one? What does it write, and what does it pass on?
2. Which string runs out first when the two lengths differ, and what happens to the digits that are left?
3. After the leftmost digits are added, can there still be something to write?
4. How long does a carry keep going once it starts?
5. What single value does each column need from the column before it?

## Traps

- **Dropping the carry.** Ask what one plus one gives in a column. Let them run `single-ones`.
- **Losing the final carry.** Ask whether the answer can be longer than either input. Let them run `carry-chain`.
- **Copying the left-over digits unchanged.** Ask: "What if a carry is waiting when the shorter string runs out?" Let them run `carry-into-leftover`.
- **Stopping at the shorter string.** Ask what happens to the digits left over in the longer one. Let them run `uneven-lengths`.

## Prerequisites

- Adding decimal numbers column by column.
- Reading digits from a string by position.
- Integer division and remainder by two.
