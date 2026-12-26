## Pattern

XOR by counting copies: when every item meets every item of another group, count how many times each one goes in, and keep only those with an odd count.

## Key insight

Two copies of a number cancel under XOR. A number of one array has one copy for each number of the other array. So it stays only when the other array's length is odd, and then it counts once.

## Questions that lead there

1. Show `question`. How many pairs are there, and what do we do with their results?
2. What is the plainest way to get the answer? Show `every-pair`, then step through it. What do you notice in the last column?
3. How many pairs would two arrays of 100,000 numbers make?
4. Take a number, XOR in 9, then XOR in 9 again. What do you have?
5. Does the order matter when you XOR many numbers together? So can a pair be split into its two numbers?
6. Show `three-copies`, then step through it. Why does one 9 stay at the end?
7. What would be left of a number that comes four times? Five times?
8. In how many pairs is one number of the first array? What decides that?
9. Show `skip-pairs`. Why is the whole top grid crossed out from the start? Step through the lower one. How many times does the code read each number?
10. Now judge each array by its own length instead. Show `own-length`, then step through it. Which numbers did the code keep, and should they have stayed?
11. What is the answer when both lengths are even? What goes in when both are odd?

## Traps

- **Judging an array by its own length.** Ask where the copies of one number lie, along a row or down a column. Let them run `parity-trap`.
- **Forgetting the second array.** Ask how many copies a number of the second array has when the first holds one number. Let them run `one-term-trap`.
- **XORing every number in once, with no check.** Ask how many pairs the 2 is in when the first array is 1, 1. Let them run `all-elements-trap`.
- **Dropping repeated numbers first.** Two equal numbers at different positions each have their own copies. Ask how long the second array is before and after. Let them run `zero-mix`.

## Prerequisites

- What XOR does to two numbers, bit by bit.
- Odd and even counts.
- One pass over a list with a running value.
