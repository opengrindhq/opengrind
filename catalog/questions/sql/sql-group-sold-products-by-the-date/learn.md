## Pattern

Collapsing many rows into one row per group, with a joined list of values inside each cell.

## Key insight

Each day should hold each product once, and the names should be joined in a set order. Remove the repeats first, then join the names. Both the count and the list depend on the repeats being gone before the join, and the order of the names has to be asked for, because the stored order is not promised.

## Questions that lead there

1. Take 4 April in the example. How many sales are there, and how many different products? Do those two numbers match?
2. Now take a day where one product sold more than once. What number does a plain count give, and what should it be?
3. Which products would you join for that day, and in what order? Does the order of the stored rows decide it?
4. What does your list look like on a day with only one product? Where does the separator go?
5. If you join the names first and count afterwards, which number do you get wrong, and why?
6. Which step has to remove repeats before the names are joined, so that each day has each product once?
7. How would you tell the join to sort its names, rather than joining them as they come?

## Traps

- **Counting every sale.** The count and the list both see the repeats. Ask how many names your list shows for 1 May. Let them run `repeated-product-day`.
- **Breaking the list for one product.** A list built by hand can leave a stray comma or space around a lone name. Ask what text your query gives on 10 May. Let them run `single-product-days`.
- **Trusting the stored order.** The list comes out in the order the rows were stored. Ask whether the table promises any order for its rows. Let them run `out-of-order-inserts`.
- **Forgetting a day with repeats across dates.** A product sold on two days might be removed across both days by mistake. Ask whether the same product can appear on two different days. Let them run `multi-day-mix`.

## Prerequisites

- Grouping rows with GROUP BY and counting them.
- Joining text values into one cell.
- Sorting text in alphabetical order.
- Telling apart repeated rows from rows that are really different.
