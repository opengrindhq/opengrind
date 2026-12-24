## Pattern

Column addition on a list of digits: one walk from the right, with a carry passed to the left.

## Key insight

All of k is a number of ones, so it can be the first carry. Each column adds its digit, writes the last digit of the total, and passes the rest on. The walk goes on while num has a digit or a carry is left.

## Questions that lead there

1. Show `question`. What number do the boxes spell, and what is it plus k?
2. Could you join the digits into one number and add k? What happens to a 64-bit integer when num has 10,000 digits?
3. Add 7 and 9 on paper. Which digit do you write, and what do you pass to the left?
4. Which column do you start with, and why?
5. A column's total is 18. What is written, and what is the carry? What if the total is 100?
6. So does a carry have to be a single digit? Then what could the first carry be, so that k is never split?
7. Show `columns`, then step through it. Before each step, what will be written, and what will the new carry be?
8. What if num runs out and a carry is left? Show `past-the-end`, then step through it.
9. Show `carry-lost`, then step through it. What did this version forget? So when exactly may the walk stop?
10. In what order were the digits written? What is left to do before returning them?
11. How many steps does the walk take for n digits? Did starting the carry at k make it faster, or only simpler?

## Traps

- **Stopping when num runs out.** Ask how many digits the answer can have, compared with num. Let them run `top-carry-trap`.
- **Starting with only the last digit of k.** Ask what happens to the other digits of k. Let them run `long-k-trap`.
- **Passing the carry on only once.** Ask what happens when the next digit is a 9 too. Let them run `all-nines`.
- **Returning the digits ones first.** Ask which digit was written first. Let them run `example-1`.

## Prerequisites

- Walking an array from its last item to its first.
- Place value: ten in one column is worth one in the next column to the left.
- Getting the last digit of a number, and the rest, with remainder and division.
