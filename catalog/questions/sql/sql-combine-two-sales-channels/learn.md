## Pattern

Putting the rows of two tables into one list, one under the other, with nothing removed. The running example is a flower shop with three website sales (Rose, the same Rose again, Daisy) and two counter sales (the same Rose once more, Fern).

## Key insight

Every row is a sale, even when it looks the same as another, so the list has as many rows as the two tables together. A stack keeps them all only if it never compares them. It also fills columns by position, so both halves must name the same columns in the same order.

## Questions that lead there

1. How many rows does each table hold, and how many should the list have? How many of them are the same Rose? (picture: shop-sales)
2. The counter table stores price first. If you copy its columns as they are under the online rows, what lands under `sold_on` for Fern? (picture: by-position)
3. How would you write the second half so that each value lands under its own heading? (picture: stacked)
4. Now the halves have the same shape. How do you put one under the other with every row kept, and how many rows come back? (picture: stacked)
5. What if the stack also removed equal rows? How many sales would be missing? (picture: merged-repeats)
6. Some people join the two tables on day, bouquet and price. What happens to Daisy and Fern? (picture: paired)
7. If the counter table had no rows, what should come back?

## Traps

- **Merging a sale that is in both tables.** They write `UNION`, which removes equal rows. Ask: "The same sale is in both tables. How many times does it appear in your result?" Let them run `identical-rows`.
- **Merging a sale repeated in one table.** They remove repeats from the online rows alone, or think only a repeat across the tables matters. Ask: "Two website sales look the same. Are they one sale or two?" Let them run `repeat-inside-online`.
- **Copying the counter columns as stored.** They write `SELECT *` in the second half. Ask: "Which column comes first in florist_counter?" Let them run `column-order`.
- **Joining the tables.** They pair rows that match, so a sale found in one table only is lost. Ask: "What does your query return when the counter table is empty?" Let them run `empty-counter-table`.

## Prerequisites

- Writing a `SELECT` that names its columns.
- Reading the order of the columns in a `CREATE TABLE` statement.
- Knowing that a table can hold two equal rows, or no rows at all.
