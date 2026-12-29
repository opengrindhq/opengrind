## Pattern

Bitmask enumeration: when there are few items to pick from, try every set of them, with each set stored as one number.

## Key insight

A row is covered exactly when its 1-columns all lie inside the picked set. With each row and each set stored as a number, that is one check. With at most 12 columns, every set can be tried.

## Questions that lead there

1. Show `question`. Pick columns 0 and 1. Which rows are covered, and what stops row 0?
2. What happens to a row with no 1s?
3. Would you pick the columns with the most 1s? Show `busiest-first`, then step through it. Why did column 0 earn nothing?
4. So can a column be judged on its own, or only as part of a whole pick?
5. Each of 12 columns is picked or not. How many sets is that?
6. For one set, what do you need to know about a row? Show `row-numbers`, then step through it. Why does no other set of columns add up to 5?
7. A row's number is 5 and the picked set is 3. Which column does the row still need, and how would you get it from the two numbers?
8. Show `try-sets`, then step through it. Why are some sets crossed out without looking at a row?
9. Why can't the best pick be missed?

## Traps

- **Picking the columns with the most 1s.** Ask how many columns a row with two 1s needs. Let them run `ones-column-trap`.
- **Leaving out the size check.** The set of every column covers every row. Ask how many columns it picks. Let them run `full-ones-skip-one`.
- **Counting a row when any of its 1-columns is picked.** Ask whether a row can be half covered. Let them run `full-ones-wide`.
- **Not counting a row with no 1s.** Ask which column it is waiting for. Let them run `example-3`.

## Prerequisites

- Reading a grid by row and column.
- Bits of a number, and what AND and NOT do to them.
- Why 12 yes-or-no choices make 4,096 combinations.
