## Pattern

Turning several columns that hold the same kind of value into one row for each value, leaving out the empty ones.

## Key insight

Each shop has its own price column, so a loaf needs one result row for each shop where it has a price. An empty price gives no row. A zero price is a real price and stays.

## Questions that lead there

1. Look at Bagel in the example. How many result rows should it give, and why?
2. How many shops have a price for Rye? How many rows should Rye give?
3. Each price sits in its own column. How would you name the shop for each column in the answer?
4. Sourdough has prices at two shops. Where does each of its two rows come from?
5. What would a test that keeps only prices above zero do to a price of 0.00?
6. Two loaves with different ids can share a name and a price at one shop. Should both appear?
7. Put the pieces together. How many rows does the example give, and what are they?

## Traps

- **Dropping the zero price.** They keep only prices above zero and lose a free loaf. Ask: "Is a price of 0.00 the same as a missing price?" Run `zero-price`.
- **Merging equal rows.** Two loaves with one name and one price look like one row. Ask: "Are these two rows the same loaf?" Run `duplicate-rows`.
- **Keeping the blanks.** They let empty prices through as zeros. Ask: "What does Bagel show at Harbour, a price or nothing?" Run `all-prices-null`.
- **Assuming three shops.** They build for all three shops, even when only one has a price. Ask: "What if only one shop prices a loaf?" Run `one-store-only`.

## Prerequisites

- Selecting columns and giving them new names.
- Combining the results of several queries that share the same columns.
- Testing whether a column holds an empty value.
- Reading a table where a column can be empty.
