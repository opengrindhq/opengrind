## Pattern

One pass over each row, keeping the largest number seen so far.

## Key insight

When two numbers share a row, the smaller one can't be the answer. So one kept number is enough, and it starts fresh from each row's first number.

## Questions that lead there

1. Show `question`. What is the answer for row 1, where every number is negative?
2. Does any row need to know about another row?
3. What is the simplest way to get one row's largest number, using a tool you already have? Show `sort-rows`, then step through it.
4. Which of the sorted numbers did we use? What was the rest of the work for?
5. Take two numbers from the same row. What do you know about the smaller one?
6. So after reading part of a row, how much of it must you remember?
7. What should you remember before reading the second number? Show `scan` and step through row 0.
8. Row 1 is next. What happens to the 9 from row 0? Step on to the end.
9. In row 2, the 7 comes twice. Does the second one change anything?
10. Could any method skip a number and still be sure?

## Traps

- **Starting at 0.** Ask: "Your row is minus 8, minus 3, minus 6. What does your code return?" Let them run `negative-trap`.
- **Setting the kept number once, before all the rows.** Ask what the code still remembers when a new row begins. Let them run `max-at-end`.
- **Stopping one number early.** Ask where in the row the largest number may sit. Let them run `max-at-end`.
- **Going down the columns instead of along the rows.** Ask how many answers a grid of two rows and three columns should give. Let them run `example-1`.

## Prerequisites

- A loop inside a loop.
- Reading a grid by row and column.
