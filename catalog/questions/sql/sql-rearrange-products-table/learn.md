## Pattern

Turning several columns that hold the same kind of value into one row for each value, an unpivot. The running example is a price list with one price column for each shop. Rye is free at Mill, two different loaves are both called Plain, and Bagel is sold nowhere.

## Key insight

Each filled price becomes a row, not each loaf. The shop's name is only a column heading, so the query has to write it. One select turns one shop's column into rows and drops its NULLs, and the three selects are stacked with every row kept. A price of zero is a value and stays. Two loaves that read the same are still two rows.

## Questions that lead there

1. Look at the price list (picture: price-list). How many rows should each loaf give, and what decides it?
2. Take Harbour alone (picture: one-shop). Which column do you read, where does the word Harbour come from, and which loaf must go?
3. Mill has a price, a free loaf and two empty prices (picture: blank-or-free). What does each test do to the free loaf and to the empty prices?
4. You have a block that works for Harbour (picture: stack). What changes for Hill and for Mill, and how do the three blocks become one result?
5. Two loaves called Plain cost the same at Harbour (picture: same-rows). What happens to them if the database removes repeated rows?
6. Suppose you pair every loaf with every shop's name first (picture: shop-list). Where does the list of names come from, and how many rows do you get?
7. Each pair needs one price (picture: pairs). How does a row find the right column, and which rows go at the end?

## Traps

- **Dropping the free loaf.** They keep only prices above zero. Ask: "A loaf costs nothing at one shop. Does that shop sell it?" Let them run `zero-price`.
- **Merging two loaves.** They stack the blocks in the way that removes repeated rows. Ask: "Two loaves are called Plain and cost the same at Harbour. How many rows should there be?" Let them run `duplicate-rows`.
- **Showing blanks as free.** They turn each NULL into zero and keep every row. Ask: "Bagel is sold nowhere. What does your result say it costs?" Let them run `all-prices-null`.

## Prerequisites

- Choosing columns in a `SELECT` and giving them new names.
- Filtering rows with `WHERE`.
- Knowing that NULL means no value, and that comparing with NULL never gives true.
