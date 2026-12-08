## Pattern

One pass over a list that keeps a running top two, where a tie at the top must not fill the second place.

## Key insight

Walk the employees once and hold two facts: the highest salary so far, and the highest salary below it. Each keeps the name of the earliest employee who earns it. A tie at the top adds nothing to second place, so the second place only moves when a new salary falls strictly between the two stored values.

## Questions that lead there

1. If you sorted the employees from highest salary to lowest, which row would hold the answer? What happens if two rows tie at the top?
2. In the first example, two employees earn the top salary. If you skip only one row, who do you land on?
3. To decide whether a new employee could be second place, what do you need to know about the highest salary so far?
4. When a new employee earns more than the current highest, where does the old highest go?
5. When a new employee earns exactly the current highest, should anything change? Why or why not?
6. Can you keep two salaries and their names, instead of the whole sorted list, and still get the right answer?

## Traps

- **Sorting and skipping one row.** The candidate sorts from highest to lowest and reads the second row. Ask what a tie at the top does to that row. Let them run `top-tie-trap`.
- **Replacing the name on a tie.** The candidate updates the stored name whenever a salary matches the stored one. Ask which of two tied employees the statement wants. Let them run `second-tie-earliest`.
- **No second place when everyone ties.** The candidate returns some name even when every salary is equal. Ask whether a second-highest salary exists in that case. Let them run `all-equal`.
- **A starting value that clashes with zero.** The candidate starts the running values at zero, so a zero salary can look like a real answer or a missing one. Ask what the starting value says about an employee who earns zero. Let them run `zero-tie`.

## Prerequisites

- Looping once over two parallel lists.
- Comparing values and updating running values as you go.
- Why sorting a whole list costs more than one pass when only two values matter.
