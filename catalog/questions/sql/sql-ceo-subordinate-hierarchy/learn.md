## Pattern

Walking down a tree stored in one table, where each row names its parent. The number of levels is unknown, so one step is repeated, and each step carries a depth and a running total.

## Key insight

A member's chain total is their superior's total plus their own pay, and their depth is their superior's depth plus one. So the walk starts at the top and goes down one level a round. Each round needs only the rows the last round found.

## Questions that lead there

1. Look at the table and the chart. Which row is the top, and what in the table tells you? (picture: crew)
2. Add up the chain down to Lu. If you already had Kofi's total, what would you add to get Lu's? (picture: one-chain)
3. Tomas has the smallest id. What goes wrong if the walk starts there? What should the first row hold? (picture: start)
4. Join the table to itself once, then twice. Who do you reach, and who is still missing? (picture: fixed-joins)
5. How could one step repeat until it finds nobody? What does each new row take from the row above it? (picture: rounds)
6. Nobody reports to either member named Bea. Should they be in the answer? Which start would lose them? (picture: leaves)
7. The walk holds ids, depths and totals. What is left to do, and which row must go? (picture: outcome)
8. The two rows for Bea look the same. Should the result keep one or both? (picture: outcome)

## Traps

- **Joining a fixed number of times.** It passes the example, then loses anyone deeper. Ask: "How far down does your join reach?" Let them run `uneven-depth`, or `twins-and-a-deep-chain`, where Lu is lost.
- **Taking the smallest id as the top.** An id says who a member is, not where they stand. Ask: "What tells you that a member is the top?" Let them run `top-not-first-id`.
- **Starting only from members who manage someone.** A direct report with nobody under them vanishes. Ask: "Does every member directly under the top appear in your result?" Let them run `leaf-under-top`.
- **Adding DISTINCT to be safe.** Two members can have equal rows, and DISTINCT merges them. Ask: "Should two members whose rows look the same give one row or two?" Let them run `twins-and-a-deep-chain`.

## Prerequisites

- Joining a table to itself on a key.
- Testing a column for NULL.
- Repeating a step until nothing new turns up.
