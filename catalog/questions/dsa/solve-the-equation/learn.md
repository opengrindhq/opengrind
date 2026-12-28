## Pattern

Read a string term by term into a few running totals, then work only with the totals.

## Key insight

A side has only two kinds of term, so two totals describe all of it: how many x, and one plain number. Taking the same amount from both sides then leaves a single line, some number of x equal to a number.

## Questions that lead there

1. Show `question`. How would you solve this one by hand?
2. What if you tried values of x one by one? When could you stop?
3. How many different kinds of term can a side have?
4. If a side had 200 terms, what would you need to remember about it? Show `two-totals`, then step through it. Ask which total changes before each step.
5. In `-x` there is no number to read. What should it add, and to which total?
6. Both sides are equal. What can you do to both so they stay equal?
7. How could you get rid of every x on the right? Show `same-from-both`, then step through it.
8. The left number is −2. What happens to the 6 on the right when you take −2 away from both sides?
9. What if no x is left on either side? Can you still divide?
10. What do the numbers tell you when they agree? Show `always-equal`, then step through it.
11. And when they differ? Show `never-equal`, then step through it.

## Traps

- **Adding the two x totals.** Ask what happens to the x on the right when both sides lose it. Let them run `bare-x-right`.
- **Reading a bare x as zero.** Ask how many x there are when no number is written. Let them run `bare-x-left`.
- **Reading a zero count as a bare x.** Ask how "no number" differs from "the number is zero". Let them run `zero-x-always`.
- **Dividing before checking for zero.** Ask what the count is when both sides have the same x. Let them run `example-2`.
- **One answer for every zero count.** Ask whether the plain numbers must agree. Let them run `x-cancels-no-answer` and `example-2`. Code with one answer for both fails one of the two.

## Prerequisites

- Splitting a string into signs, numbers and letters.
- Adding and taking away negative integers.
- Knowing that an equation says two sides have the same value.
