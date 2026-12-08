## Pattern

Giving each item a place in a ranking, where items with equal values share a place.

## Key insight

Equal values must count as one step. Number the distinct values, not the rows. Then each tied group gets one place, and the next group gets the next number.

## Questions that lead there

1. In the example, how many distinct totals are there, and how many places should you expect?
2. What would change if Cleo and Dev both had 35? Which place would they share?
3. Suppose Ana and Ben both have 41. What place does 38 get? Count the totals above it, not the entries.
4. Say Ana and Ben both have 41. If you numbered every entry row in order, what number would the entry with 38 get?
5. What is the smallest set of rows you need so that each total appears only once?
6. Once each total has one row, how would you number them from highest to lowest so that equal totals share a number?
7. What should the result look like for an empty table?

## Traps

- **Numbering entry rows.** Each tied entry gets its own number. Ask: how many rows does a total shared by two entries give? Let them run `ties-at-top`.
- **Skipping numbers after a tie.** The next total jumps past the tied places. Ask: after two entries share the top total, what place does the next total take? Let them run `ties-at-top`.
- **Missing a longer tie.** A group of three can be handled wrong by row numbering. Ask: how many entries share 47, and how many places does that group use? Let them run `several-ties`.
- **Forgetting the lowest group.** Ties at the bottom can get a place that skips. Ask: where does the lowest total end up? Let them run `ties-at-bottom`.

## Prerequisites

- Reading a sorted list from highest to lowest.
- Choosing distinct values with SELECT DISTINCT.
- Numbering rows over an ordering in a query.
- The idea that equal values can share one number.
