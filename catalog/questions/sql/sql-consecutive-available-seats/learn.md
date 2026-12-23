## Pattern

Finding rows whose neighbour in a numbered line passes a test, where a missing number breaks the line. The running example is a row of seats: 11, 12 and 13 are free, 14 does not exist, 15 is free, 16 is taken, and 17 is free.

## Key insight

The seat beside a seat is another row of the same table, and its number says where: one lower or one higher. So a free seat looks up both numbers and stays when either one is a free seat. The place in the table says nothing, because a number can be missing. Asking only whether a free neighbour exists keeps each seat to one row.

## Questions that lead there

1. Look at the seats in the table and on the deck (picture: deck). Which free seats have a free seat right beside them, and why is 15 not one of them?
2. Suppose we call two seats neighbours when their rows are next to each other in the table (picture: places). What happens to 13 and 15? What should we compare instead?
3. Seat 16 has a free seat on both sides (picture: lookups). Can it be in the answer?
4. Which two numbers does seat 15 look for, and what does it find at each (picture: lookups)?
5. Suppose we ask only about the seat one higher (picture: either-side). Which seat of the run is lost? How do we get it back?
6. How many free neighbours does seat 12 have, and how many rows does a join give for it (picture: once)? What could we ask so that it comes back once?

## Traps

- **Checking one side only.** They test only the seat one higher, so the last seat of a run drops out. Ask: "Two free seats stand together with taken seats around them. Where is the second one's free neighbour?" Let them run `pair-ends`.
- **Place in the table instead of the number.** They compare each row with the row before and after it, so two seats across a missing number look adjacent. Ask: "Seat 3 is not in the table. Are seats 2 and 4 next to each other?" Let them run `gap-breaks-adjacency`.
- **A row for each neighbour.** They join each free seat to its free neighbours, so a seat inside a run comes back twice. Ask: "How many rows does your join give for a seat with a free seat on both sides?" Let them run `long-run`.

## Prerequisites

- Filtering rows with a condition on one column.
- Reading the same table twice under two names.
- Combining conditions with AND and OR, and where the brackets go.
- What EXISTS asks, at least in outline.
