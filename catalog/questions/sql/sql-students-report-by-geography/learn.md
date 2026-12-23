## Pattern

Turn several lists into columns side by side, with one row for each position and an empty cell where a list has run out.

## Key insight

The names on one row share only their place, and each place is counted inside one district. Number the names in each district first. Then put each name in its district's column, and fold the rows that share a number into one. The longest list decides how many rows there are.

## Questions that lead there

1. Look at the pupils. Write each district's names in order by hand. Which names go on the first row of the report? (picture: pupils)
2. Does any column tell you that row? What would you have to work out for each name? (picture: pupils)
3. Where should the count start again, and what order should it follow? (picture: numbering)
4. Tess was added before Cole. What goes wrong if the numbers follow the ids? (picture: numbering)
5. There are six pupils. How many rows does the report need, and which list tells you? (picture: positions)
6. Take position 1. Which names join to it? Which names join to position 3? (picture: match)
7. After the join there is a row for each name. How would you put each name in its own district's column? (picture: pivot)
8. Position 1 now has three rows with one name each. How do you make them one row, and why is no name lost? (picture: pivot)
9. If harbour's list sets the number of rows, who goes missing? (picture: short-limit)
10. Nobody lives in riverside. Does its column still appear, and what is in it? (picture: empty-district)
11. The longest list has a name at every position. Do you still need the separate list of positions?

## Traps

- **Numbering by id.** The names come out in the order they were added. Ask: "Zoe was added before Tom. Who should come first in harbour?" Let them run `ids-not-alphabetical`.
- **Letting harbour set the rows.** The report stops when harbour's list stops, so longer lists lose names. Ask: "Which list decides how many rows the report has?" Let them run `harbour-shortest`.
- **Leaving the rows unfolded.** Each name stays on a row of its own, with empty cells beside it. Ask: "How many rows should position 1 have?" Let them run `three-lengths`.
- **Losing an empty district.** The columns come from the districts found in the table, so one with no pupils disappears. Ask: "What should riverside's column show when nobody lives there?" Let them run `riverside-empty`.

## Prerequisites

- Sorting rows, and grouping them with one value for each group.
- Joining two tables on equal values.
- `CASE`, and that it gives NULL when nothing matches.
- What a window function is, at least in outline.
