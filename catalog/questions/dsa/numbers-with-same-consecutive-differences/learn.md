## Pattern

Build every answer one digit at a time, and only with digits that keep the rule.

## Key insight

What can come next depends only on the last digit: that digit plus `k`, or that digit minus `k`. So a number that breaks the rule is never built, and only a first digit can ever get stuck.

## Questions that lead there

1. Show `question`. What must hold between a digit and the one before it? May the next digit be smaller?
2. How would you find all of them with no cleverness at all? Show `every-number`, then step through it.
3. How many numbers have nine digits? How many of them would you guess survive?
4. Take the first digit 4 and a gap of 4. Which second digits can work? How many cells of that row did we need to look at?
5. Show `next-digit`, then step through it. When does a row give two numbers, and when only one?
6. Now a third digit. To grow 15, do you need to know that it began with a 1? Show `rounds`, then step through it.
7. How many rounds does it take to reach `n` digits?
8. What happens to the two candidates when `k` is 0?
9. Could we build many numbers that get stuck before the end? Show `dead-ends`, one stage at a time: which digits have no line?
10. Say we just stepped from 1 up to 7. Why is there always a next digit?
11. So how does the number of values in a round compare with the size of the answer? What is the total cost?

## Traps

- **Banning every zero.** Ask: "Is a zero forbidden only at the start, or everywhere?" Let them run `min-size-n2-k4`, where 40 goes missing.
- **Only going up.** Ask: "Does the rule allow the next digit to be smaller?" Let them run `trap-only-plus`, where 20 goes missing.
- **Doubled numbers when the gap is 0.** Ask: "How many different digits are the two candidates when the gap is 0?" Let them run `trap-repeat-zeros`, where 1111 comes out eight times.

## Prerequisites

- Reading the last digit of a number with a remainder, and adding a digit at its end.
- Growing a list of partial answers one step at a time.
