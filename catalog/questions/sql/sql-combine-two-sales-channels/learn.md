## Pattern

Putting the rows of two tables into one list, with the same columns in the same order.

## Key insight

Two lists of rows can sit one under the other. Each row stays as it is, so a sale that is in both tables comes back once from each table. Name the columns in the same order in both halves, because a column with the wrong position puts its values in the wrong place.

## Questions that lead there

1. In the example, how many rows does florist_online have, and how many does florist_counter have?
2. What should the row count of your answer be, if you add those two counts together?
3. Look at the column order of florist_counter. Which column comes first there, and which one comes first in florist_online?
4. If you copied every column of florist_counter into a list shaped like florist_online, which value would land in the sold_on column?
5. If one table has no rows at all, how many rows should come from it?
6. Suppose the same sale is in both tables. Should it come back once or twice, and what does the statement say?
7. Which plain SQL way lets two query results sit one under the other, with every row kept?

## Traps

- **Dropping repeated rows.** Repeats look like noise, so they remove them. Ask: does the statement want a sale in both tables once, or once from each table? Let them run `identical-rows`.
- **Matching columns by position.** They copy the counter table with every column, in its own order. Ask: which column is first in florist_counter? Let them run `column-order`.
- **Assuming both tables have rows.** They forget that one table can be empty. Ask: what does your answer give if florist_counter has no rows? Let them run `empty-counter-table`.

## Prerequisites

- Reading a SELECT that names its columns.
- Knowing that a table can hold no rows at all.
- Reading the column order in a CREATE TABLE statement.
