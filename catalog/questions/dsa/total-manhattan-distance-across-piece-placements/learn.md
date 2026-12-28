## Pattern

Count how much each pair of cells adds to the answer, not how much each placement adds (the contribution technique). Then count with binomial coefficients under a prime modulus.

## Key insight

Every pair of cells sits in exactly C(m × n - 2, k - 2) placements, because the other pieces are free to go anywhere else. So measure each pair once and multiply. A distance is rows plus columns, so the two can be added up apart, each with a short formula.

## Questions that lead there

1. Show `question`. What does this one placement add, and what does the answer add up?
2. How would you solve it with no cleverness? Show `placements`, then step through it.
3. Read down one column of the finished picture. How often was that pair of cells measured? And the other pairs?
4. Fix pieces on two cells. How many pieces are left, and how many cells can they go on?
5. So what do you multiply by, and what is left to work out?
6. Two cells are one row apart. Does that change when one of them moves along its row?
7. How many pairs of cells does one pair of rows stand for? Show `gaps`, then step through it.
8. A line of 3 cells has how many walls? How many do you cross from A to C? Show `walls`, one drawing at a time.
9. How many ways are there to choose 3 walls from `n + 1`? What does that give for the whole line?
10. The count of placements is a fraction. How do you divide when you only keep remainders?

## Traps

- **Mixing up the two sides.** The pairs of columns are multiplied by the rows squared, since each end can be in any row. A square grid hides the mistake. Let them run `two-by-three-pair`.
- **Counting each pair in both orders.** Ask how many pairs two cells make. Let them run `one-by-two`.
- **Forgetting that both ends are free.** One pair of columns stands for rows times rows pairs of cells, not just one per row. Let them run `example-1`.
- **Choosing k more pieces, not k - 2.** Two of the pieces already sit on the pair. On a full grid this gives 0. Let them run `example-3`.
- **Dividing remainders.** Plain division works while the numbers are small, then breaks. Let them run `seven-by-nine`.
- **32-bit sums.** The distances alone pass 10^14. Ask which type holds that in Java or C++. Let them run `long-line-full`.

## Prerequisites

- The number of ways to choose b things from a.
- Remainders under multiplication, and the modular inverse for a prime modulus.
- Fast powers by squaring.
