## Pattern

Finding items that sit next to another item in a numbered row, where a missing number breaks the link.

## Key insight

Two seats are next to each other only when their numbers differ by exactly one and both seats exist. So a free seat qualifies when the seat one number above or one number below it is also free. Check both directions, and keep each seat once.

## Questions that lead there

1. In the example, which free seats have a free seat beside them? Name one, and say which seat it sits beside.
2. Seat 1 is free, but seat 2 is taken. Does seat 1 qualify? What about seat 4, with seat 3 free and seat 5 taken?
3. Seats 3, 4 and 5 all qualify. For each one, is the free seat that makes it count above it, below it, or both?
4. If a number is missing from the table, what decides whether two seats are next to each other? Is their place in the table enough?
5. A run of four free seats has two middle seats. How many free neighbours does each middle seat have, and how many rows would a join to both neighbours give for it?
6. How could you test one side of a seat at a time, and then combine the two tests so that a seat with two free neighbours is still returned once?
7. Once each free seat can be tested, what else must hold for the result to be right, and in what order should the rows come?

## Traps

- **Checking one side only.** They test only the seat one number higher, so the second seat of a pair drops out. In the example, seat 5 has a free seat only before it. Does your check ever look at that side? Run `pair-ends`.
- **Table position instead of seat number.** They count places in the table, so seats across a missing number look adjacent. If seat 3 is not in the table, are seats 2 and 4 next to each other? Run `gap-breaks-adjacency`.
- **Repeats inside a run.** They join to each neighbour, so a middle seat comes back once for each free neighbour. How many rows does a middle seat produce if it has two free neighbours? Run `long-run`.
- **Inventing a row.** They return a seat with no free neighbour, or a row when nothing qualifies. A single free seat with taken seats on both sides: what should the result hold? Run `single-seat`.

## Prerequisites

- Filtering rows with a condition on one column.
- Using EXISTS or a join to check for a matching row.
- Combining two conditions with OR.
- Sorting a result with ORDER BY.
