## Pattern

Dynamic programming on the last group, one row for each number of groups. The search for the best start is sped up with the convex hull trick: each start is a line, and only lines that are lowest somewhere are kept.

## Key insight

With the end's own square left out, the total for a last group from one start is a straight line in the end's position. A later start falls faster. Once it is cheaper it stays cheaper, so an earlier start can be dropped for good.

## Questions that lead there

1. Show `question`. What does one group over everything cost? What does cutting before the last index change?
2. Look only at the last group. What do you need to know about the indexes before it?
3. Does it matter how those earlier indexes were split, or only what they cost?
4. Show `every-start`, then step through it. Before each step in the last row, ask which starts will be tried.
5. How many cells did that look at? How many would it be for a thousand indexes and a thousand groups?
6. Multiply out the squared gap. Which part is the same for every start? What shape is the rest?
7. Show `three-lines` with the first two starts. Can start 1 ever be cheaper again after the crossing?
8. Add the third start. Is there any end where start 2 is still the lowest?
9. So which starts are worth keeping, and in what order? Show `queue`, then step through it.
10. Why can the front leave and never come back?
11. How many times can one start join and leave in one row?

## Traps

- **Using exactly k groups.** Every group pays a fee, so fewer can be cheaper. Let them run `exactly-k-trap`.
- **Filling one row in place.** Reading totals already updated in this row lets it use more groups than it has. Let them run `example-1`.
- **Keeping the earlier of two equal positions.** Their lines are parallel, so only the lower one matters, whichever came first. Let them run `example-4`.
- **Dropping only from the front.** A start that can never lead stays in the way of a cheaper one behind it. Let them run `cheap-middle`.
- **Dividing to find where two lines cross.** Without its own case for equal positions, two starts at the same position divide by zero. Let them run `all-same-position`.
- **Products in 32 bits.** The compared products reach about 2 × 10¹³. Let them run `random-full`.

## Prerequisites

- Filling rows of saved answers, where each row reads only the one before it.
- The equation of a straight line, and where two lines cross.
- A queue that can also drop items from its back.
