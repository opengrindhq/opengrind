## Pattern

Keeping the rows that match a value found per group, where each row is compared with its own group's earliest year.

## Key insight

Each sale line is judged against the earliest year of its own item, not the earliest year of the whole table. A line is kept when its year equals that item's earliest year. Nothing is collapsed, so every first-year line survives.

## Questions that lead there

1. In the example, how many lines does item 1 have, and which years are they in?
2. Which lines of item 1 should come back, and which should not? What separates them?
3. How would you find the earliest year for item 1 on its own?
4. Do items 2 and 3 start in the same year as item 1 here? What would change if one of them started later?
5. If you took the earliest year from the whole table, which item could lose all its lines? Name a case.
6. Can the test on one line ask for the earliest year of that line's own item?
7. Once each line is tested this way, what is left to check about how many rows come back?

## Traps

- **Collapsing to one line per item.** They group the sales by item and read units and price from one row. Ask: "Item 5 sold three lines in its first year. How many rows would your query give for item 5?" Run `multiple-first-year`.
- **One year for the whole table.** They take the earliest year across all lines. Ask: "Item 8 first sold in 2022. Which year does your test compare its lines against?" Run `late-starter`.
- **Removing repeats.** They add DISTINCT to tidy the result. Ask: "Two sales of item 9 have the same units and price. Are they one sale or two?" Run `identical-sales`.
- **Keeping later years.** They return every line of an item that is from its first year or later. Ask: "Item 13 sold in 2021 and again in 2022. Which of its lines should the answer show?" Run `single-sale-per-item`, where item 13's 2022 line must not come back.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Writing a subquery that returns a single value.
- Matching the outer row and the inner rows on a shared column.
- Using an aggregate function over a column.
