## Pattern

Building a ranked table from rows where each match gives a result for both sides.

## Key insight

Each match is two results, one for each team. A team that only played away still has results, and a list built from the home column misses it. Once every team has its own rows, the table is a plain summary.

## Questions that lead there

1. In the example, how many matches did Cedar play, and in which columns does its name appear?
2. For Cedar in fixture 3, which column holds its goals and which holds the goals against it?
3. Does any team in the example appear only in the away column? If one did, would a list of home teams find it?
4. Elm and Cedar both have 1 point. What settles which one is higher?
5. How many points does a draw give each side, and where does that show in the table?
6. How many rows should the answer have, and what decides their order?
7. If each match gave two rows, one per team, what would you group by to get one line per team?

## Traps

- **Reading only the home column.** A team that only plays away goes missing. Ask: "Would a list of home teams find every team that played?" Let them run `away-only-team`.
- **Giving a draw no points.** They score a draw as a loss. Ask: "What does a draw give each side, and where does that appear in your points column?" Let them run `draw-result`.
- **Ordering by points alone.** Teams on equal points come out in an arbitrary order. Ask: "When two teams have equal points, what does your query do with them?" Let them run `equal-points`.

## Prerequisites

- Grouping rows and summing a column.
- Scoring a match with a CASE expression.
- Sorting by several columns, most important first.
- Reading a table where a name can sit in either of two columns.
