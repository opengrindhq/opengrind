## Pattern

Kadane's algorithm: one pass that keeps the best run ending at the current number, and the best total seen so far.

## Key insight

Two runs that end at the same number gain the same later numbers, so whichever is ahead stays ahead. Only one run needs keeping. If it totals less than zero, drop it and start fresh.

## Questions that lead there

1. Show `question`. What counts as a run? Can a negative number ever belong in the best one?
2. How would you find the best run with no cleverness at all? Show `every-run`, then step through it: each step adds one number and writes one run's total. What is reused along a row?
3. How many runs is that for 100,000 numbers?
4. Now read the grid by columns. What do all the runs in one column share?
5. Take two runs that end at the same number. Show `same-tail` one stage at a time. What do the later numbers do to the gap between them?
6. So when is the part in front worth carrying, and when should you drop it?
7. At each number, how many runs are still worth adding up? Show `walk`, then step through it.
8. In the first step of `walk`, the kept run falls below zero. Why keep it there, and when does it go?
9. Once each column has one open run, where is the answer?
10. What if the part in front totals exactly zero? Show `level`, then step through it.
11. What if no number is above zero? Show `below-zero`, then step through it.

## Traps

- **Resetting the total to zero.** Zero is the total of no numbers, and a run needs at least one. Ask: "What is the answer when every number is negative?" Let them run `all-negative`.
- **Only the whole list or one number.** Ask whether a run in the middle can win. Let them run `best-middle`.
- **Never dropping the old run.** Ask whether the part after a dip can beat the whole list. Let them run `dip-then-rise`.
- **Returning the last run's total.** The kept run can fall after its peak, so the best must be remembered apart. Let them run `falling-from-peak`.

## Prerequisites

- Arrays and a single pass over them.
- Adding negative numbers, and keeping a running total.
