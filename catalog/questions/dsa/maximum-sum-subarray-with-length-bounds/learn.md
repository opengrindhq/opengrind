## Pattern

A monotonic deque over prefix sums: keep a queue of the starts that can still win, with the smallest running total at the front.

## Key insight

A run's total is one running total minus an earlier one. For a fixed end, only the smallest allowed earlier total matters. A newer start whose total is no bigger beats every older one, because it also stays allowed longer.

## Questions that lead there

1. Show `question`. Which runs may you choose, and what do `low` and `high` rule out?
2. How would you find the best one with no cleverness at all? Show `every-run`, then step through it. Which days get added again and again?
3. How could you get any run's total from two numbers? Show `pairs`, then step through it.
4. For one end, which starts are allowed? What happens to them when the end moves one day right?
5. At a fixed end, which allowed start gives the best run?
6. A new start arrives, and an older one has the same total or a bigger one. Can the older start ever win again?
7. When is a start too old, and can it ever be allowed again?
8. After those drops, where is the smallest total? Show `queue`, then step through it.
9. What happens if `high` is never checked? Show `no-upper`, then step through it.

## Traps

- **Ignoring the upper limit.** Ask what a run of three good days does when the limit is two. Let them run `upper-bound-trap`: it returns 12, and the answer is 8.
- **Ignoring the lower limit.** Ask whether a single good day is allowed when the shortest run is two days. Let them run `lower-bound-trap`: it returns 10, and the answer is -20.
- **Starting the best at zero.** Ask what the answer is when every day is a loss. Let them run `all-negative-exact`: it returns 0, and the answer is -6.
- **Dropping the front one day too soon.** Ask whether a run of the full allowed length counts. Let them run `example-1`: it returns 3, and the answer is 6.

## Prerequisites

- Running totals, and a run's total as the difference of two of them.
- A double-ended queue, with items leaving from both ends.
