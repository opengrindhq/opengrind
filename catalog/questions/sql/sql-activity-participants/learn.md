## Pattern

Comparing each group with the ends of all the groups: a count for each group, the lowest and highest of those counts, then a strict test of every group against both.

## Key insight

The two ends are counts, and they come only from circles that have readers. So first make one row for each such circle, then take the lowest and the highest count from those same rows. A circle comes back only when its count is strictly between them, so every circle that shares an end is left out.

## Questions that lead there

1. How many readers does each of the five circles have, and which circles do we want back? (picture: meet)
2. The joins table has a row for each reader. How do you get one row for each circle, with its count? (picture: count-each)
3. Nobody has joined Cedar. What happens to it when the two tables are joined? (picture: count-each)
4. Which counts should the lowest and the highest be taken from? (picture: two-ends)
5. If Cedar gets a count of zero, which circle wrongly comes back? (picture: empty-circle)
6. Acorn's count is level with the lowest. Which sign keeps it out? (picture: strict-tests)
7. Dune and Ember share the highest count. What happens if you sort the circles and drop one from each end? (picture: tied-end)
8. If every circle has the same count, which circles lie between the ends? (picture: nothing-between)

## Traps

- **Counting an empty circle as zero.** A left join gives a circle with no readers a count of zero, and that becomes the lowest count. Ask: "What count does a circle with no readers get, and should that count be the lowest?" Let them run `zero-circle-minimum`.
- **Dropping one circle at each end.** When two circles share the highest count, only one of them goes. Ask: "How many circles does your query drop at the top?" Let them run `tied-maximum`.
- **Judging by position.** Numbered rows get different numbers even when their counts are equal, so a middle row comes back. Ask: "Which circle comes first when every count is equal?" Let them run `all-equal`.
- **Letting the ends in.** With greater-or-equal and less-or-equal, every circle passes. Ask: "Can any count be below the lowest one?" Let them run `empty-and-tied-top`.

## Prerequisites

- Grouping rows with `GROUP BY` and counting each group.
- Joining two tables, and what a left join keeps that a plain join drops.
- Reading a query's result as a table for the next query, with `WITH`.
- A subquery that returns one value, such as a `MIN` or a `MAX`.
