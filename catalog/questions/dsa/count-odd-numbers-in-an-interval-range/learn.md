## Pattern

Count something that repeats every two numbers with a division, not a loop. Then subtract two counts that both start at 0.

## Key insight

From 0 on, each even number pairs with the odd number after it, so every pair holds one odd number. A number left over is always even, so rounding the number of pairs down never loses an odd one.

## Questions that lead there

1. Show `question`. Which of these numbers count, and are both ends part of the range?
2. How would you count them with no cleverness at all? Show `one-by-one`, then step through it.
3. How many visits does that make from 0 to a billion?
4. Look at the numbers in order. What can you say about the number after an even one?
5. Put each even number together with the odd number after it, from 0. How many odd numbers does each pair hold?
6. How many numbers are there from 0 to 15? So how many pairs?
7. That counts some odd numbers we don't want. Which ones, and how many? Show `pairs`, then step through it.
8. What if a number is left over with no partner? Show `split-pair`. Why is it safe to drop 6?
9. Would a leftover still be even if the pairs started at `low`? Show `half-the-length`.

## Traps

- **Taking half of the range's length.** Ask which number is left over when both ends are odd. Let them run `both-odd-ends`, and show the picture half-the-length.
- **Halving high without adding 1.** Ask how many numbers there are from 0 to 7. Let them run `odd-single`, and show the picture ends-halved.
- **Taking away the count up to low, not below it.** Ask whether low itself is in the range. Let them run `example-2`.
- **Visiting every number.** Ask how many visits the widest range needs. Let them run `whole-span`.

## Prerequisites

- Even and odd numbers.
- Division that rounds down.
