## Pattern

Read a list once and keep a few running numbers: a total, the lowest so far and the highest so far. Combine them at the end.

## Key insight

The order of the list never changes its sum. So add up everyone, then take the lowest and the highest out of the total. What is left is the sum of the other `n - 2` salaries. Finding the two takes one pass, not a sort.

## Questions that lead there

1. Show `question`. Which two salaries does the average leave out? Did their places in the list help you find them?
2. How many salaries are left to average? How many would be left from a list of seven?
3. How could we bring the lowest and the highest to places we know? Show `sorted`, then step through it.
4. Stop at the sum. Would it change if the green salaries were in another order? So what did the sort give us that we used?
5. If you may read the list only once, which numbers would you keep as you go?
6. Show `one-pass` at its first step. Why do the lowest and the highest both start at the first salary, and not at zero?
7. Step on until 8800 is read. Why does 5000 turn green, and can a later salary ever change that?
8. Stop after the last salary is read. How do you get the sum of the green salaries from the three numbers you kept?
9. What do you divide by, and what if it doesn't divide evenly?
10. What does this pass cost in time, and in space?
11. Show `front-and-back`, then step through it. Why is dropping the first and the last box not enough?

## Traps

- **Dropping the first and the last box.** Ask where the lowest salary sits in 9000, 1000, 5000. Let them run `unsorted-ends`.
- **Whole-number division.** Ask what the answer looks like when the division leaves a remainder. Let them run `remainder-trap`.
- **Not comparing the last salary.** Ask what happens when the last salary is the lowest. Let them run `last-is-lowest`.
- **Starting the lowest at zero.** Ask which salary could ever go below it. Let them run `example-1`.

## Prerequisites

- Looping over a list and keeping a running total.
- Taking the smaller or the larger of two numbers.
- The difference between whole-number and decimal division.
