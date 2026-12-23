## Pattern

Binary search on the answer: guess a value, count the cells at most it, and rule out every value on one side.

## Key insight

The median is the smallest value with more than half the cells at most it. That count never falls as the guess grows, so one count settles a whole side. Each row is sorted, so the count takes one search in each row.

## Questions that lead there

1. Show `question`. How many cells are there, and which one in sorted order is the median?
2. With no cleverness at all, how would you find it? Show `sort-cells`, then step through it.
3. What does sorting everything do that we didn't need? What did we know about the rows that it never used?
4. Suppose I say the median is 5 or less. How could you check that without sorting? Show `one-guess`, one stage at a time.
5. In one sorted row, where are the cells at most 5? How would you find where they end in a very long row?
6. Raise the guess by one. Can the count go down? Show `count-grows`, one stage at a time.
7. Which guess is the median, if you can see every column?
8. What is the smallest guess worth trying, and the largest? Which cells do you read to find them?
9. You try the middle guess. What do you drop when the count is enough? What do you drop when it isn't? Show `halve-values`, then step through it.
10. When the count is enough, why does `high` move onto `mid` and not below it?

## Traps

- **Counting only the cells below the guess.** Ask: "If the guess is the median, is its own cell counted?" Let them run `single-row-distinct`.
- **Trusting the middle row alone.** Ask what the other rows could hold. Let them run `middle-row-is-small`, where the middle row holds the smallest values.
- **Taking the median of the rows' medians.** Let them try the rows 1, 2, 9 and 1, 3, 9 and 4, 5, 6. The rows' middles give 3, but the median is 4. `random-grid` catches it too.
- **Taking the range from the first row.** Ask which rows hold the smallest and the largest cell. Let them run `middle-row-is-small`, where neither is in the first row.

## Prerequisites

- Binary search in a sorted list, to find where the values at most a number end.
- What a median is.
