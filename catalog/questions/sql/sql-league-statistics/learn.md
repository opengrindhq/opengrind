## Pattern

Totals for each team, or player, or account, when one stored row belongs to two of them: write the row once for each side, stack the two halves, then group and sort.

## Key insight

Each match is two results, one for each team. Give each result its own row, with that team's own goals first, and keep every row even when two look the same. After that the league table is a plain total for each team, and every team that played is in it.

## Questions that lead there

1. What does one row of `fixtures` tell you, and about how many teams? (picture: fixtures-table)
2. Read Otter's matches by hand. Which columns hold its name, and which hold its own goals? (picture: fixtures-table)
3. If you group by `home_team`, which matches does each team lose, and which team has no row at all? (picture: home-only)
4. Take Bison against Lynx. If each team had its own row for that match, what would the two rows say? (picture: two-halves)
5. When you read the table again for the away team, what has to change besides the team? (picture: two-halves)
6. Bison won twice by the same score. What happens to those two rows if repeated rows are removed? (picture: stacking)
7. Looking at one row, how do you know if that team won, drew or lost? What does each side of a draw get? (picture: scoring)
8. Put Stoat's rows together. Which numbers do you count, and which do you add? (picture: totals)
9. Otter and Stoat have the same points. What settles which one is higher? (picture: tie-break)
10. What if two teams are level on goal difference as well, and then on goals scored? (picture: deeper-ties)
11. Read the final table. How could you check the goal columns without looking at the matches again? (picture: league)

## Traps

- **Reading only the home column.** The list of teams comes from `home_team`, so a team that only plays away goes missing. Ask: "Would a list of home teams find every team that played?" Let them run `away-only-team`.
- **Removing repeated rows.** The two halves are put together without repeats, so two matches with the same score count as one. Ask: "How many matches do you count for a team that wins twice by the same score?" Let them run `same-score-twice`.
- **Giving a draw no points.** A draw is scored like a loss, so both sides are a point short. Ask: "What does a draw give each side, and where is that in your query?" Let them run `draw-result`.
- **Ordering by points and then name.** Teams level on points come out in alphabetical order. Ask: "When two teams have equal points, what should decide first?" Let them run `equal-points`.

## Prerequisites

- Stacking the rows of two queries, with or without repeats.
- Grouping rows, and counting and adding within a group.
- Choosing a value with a CASE expression.
- Sorting by several columns, each in its own direction.
