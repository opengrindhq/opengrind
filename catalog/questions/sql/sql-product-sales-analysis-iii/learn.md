## Pattern

Keeping the rows that match a value found for their own group, without collapsing the group.

## Key insight

Each sale line is compared with the earliest year of its own item, not of the whole table. The line stays when the two years are equal. The filter merges nothing, so every first-year line keeps its own row.

## Questions that lead there

1. Look at the sale lines (picture: sales). In which year did each item first sell, and which lines should stay?
2. Suppose we group by item and take the smallest year. Are the years right? How many first-year lines does each item have, and how many rows does it get? (picture: one-row)
3. So we keep the lines apart and test one at a time. For sale 5, which lines do we need to read to find its item's first year? (picture: one-line)
4. What condition makes the subquery read only those lines? (picture: one-line)
5. Now test every line the same way. Sales 2, 3 and 6 are all from 2022. Why does only sale 3 go? (picture: every-line)
6. What if the subquery forgets the item and takes one earliest year for the whole table? Which lines are lost? (picture: one-year)
7. What if we list every item's first year and keep any year in the list? Which line gets in, and whose year let it in? (picture: any-year)
8. Sales 1 and 4 look the same in the output. What would DISTINCT do to them, and is that right? (picture: twins)
9. Which rows come back, and why is each of the others left out? (picture: answer)

## Traps

- **One row for each item.** They group the sales by item and read units and price from the group. Ask: "Item 5 has three lines in its first year. How many rows does your query give for it?" Let them run `multiple-first-year`.
- **One year for the whole table.** They take the earliest year across all lines. Ask: "Item 8 first sold in 2022. Which year does your test compare its lines with?" Let them run `late-starter`.
- **Any item's first year.** They keep every line whose year is in a list of first years. Ask: "Item 31 sold again in 2022. Whose first year is that?" Let them run `another-items-first-year`.
- **Merging equal lines.** They add DISTINCT to tidy the result. Ask: "Two sales of item 9 have the same units and price. Are they one sale or two?" Let them run `identical-sales`.

## Prerequisites

- Filtering rows with `WHERE`.
- Taking the smallest value of a column, and why grouping gives one row for each group.
- A subquery that returns one value.
- Giving a table a short name, so one query can read it twice.
