## Pattern

Fix two rows so the grid becomes one line of numbers. Then, for each end column, find the best earlier running total by binary search in sorted order.

## Key insight

With the top and bottom rows fixed, each column adds up to one number, and a rectangle is a run of those numbers. A run's total is the running total at its end minus the one before it starts. To stay within k, the one before must be at least the running total minus k. The smallest such total leaves the most, and sorted order finds it in one lookup.

## Questions that lead there

1. Show `question`. Which rectangles total 3 or less, and which of those is the largest?
2. How would you find it with no cleverness? Show `every-rectangle`, then step through it.
3. When a total goes above k, why can't you stop making that rectangle bigger?
4. About how many rectangles does a 100 by 100 grid have?
5. Suppose the grid had only one row. What would a rectangle be then?
6. Now fix a top row and a bottom row. What does each column between them give you? Show `one-line`, then step through it.
7. On the line 3, 8, -2, what is the running total after each number?
8. The running total at the end is 9. If the run starts at the 8, which total do you take away, and what is left?
9. With k at 7, which earlier totals would leave too much? Of the rest, which leaves the most?
10. How could you find that one without looking at them all? Show `one-lookup`, then step through it.
11. At the second column of rows 0 and 1, why is every rectangle crossed out?
12. Why does each pair of rows start again with only the total 0?

## Traps

- **Only full-width strips.** Ask: "Does the best rectangle have to span every column?" Let them run `tall-left-column`.
- **Checking only the largest run.** Ask: "If the largest run is above the limit, what else could fit?" Let them run `two-wide-row`.
- **Taking away the largest earlier total.** Ask: "Does taking away more leave more, or less?" Let them run `row-of-four`.
- **Forgetting the empty start.** Ask: "What was the running total before the first column?" Let them run `one-negative-cell`.
- **Starting the best at 0.** Ask: "What if every rectangle has a negative total?" Let them run `all-negative-low`.
- **Keeping the totals from the last pair of rows.** Ask: "Does a total from another line belong to this rectangle?" Let them run `hundreds-small-limit`.

## Prerequisites

- Running totals along a line of numbers.
- Binary search for the first value that is large enough.
- A collection that stays sorted as you add to it.
