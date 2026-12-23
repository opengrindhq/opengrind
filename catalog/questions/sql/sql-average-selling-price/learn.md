## Pattern

An average for each group, weighted by a quantity, when the value to average sits in another table and holds for a range of dates. Groups with no records must still come back.

## Key insight

Give each sale the one price whose period holds its day, with both end days counted. The average is then the money over the units, because a price counts once for each unit sold at it, not once for each sale. Start from the products, so a product with no sales keeps a row, and show 0 where there is nothing to add.

## Questions that lead there

1. Three products, three sales and four price periods. Which product was never sold, and what should its average show? (picture: stall)
2. Match the products to their sales the plain way. Who is missing, and which table should decide who appears? (picture: every-product)
3. Match the sales to the prices by item_code only. How many prices does each Goat cheese sale get, and which one is right? (picture: which-price)
4. What must be true of a sale's day and a period's two dates for the price to hold? (picture: which-price)
5. Plum jam has no sale, so its sold_on is NULL. What happens to its row if you test the day after the joins, in a filter, and what if the test is part of the join? (picture: which-price)
6. The first Goat cheese sale is on the last day of the old price. What does the test give if that day is left out, and what happens to its unit and its money? (picture: period-ends)
7. Goat cheese sold one unit at the old price and two at the new one. If you write down a price for each unit, what is the average? Why is the plain average of the two prices lower? (picture: count-units)
8. How do you get the same total from one row a sale, without a row for each unit? (picture: one-row-each)
9. Which rows go in one group, and which two sums do you divide? (picture: one-row-each)
10. What do Plum jam's sums give, and how do you turn that into 0? (picture: one-row-each)

## Traps

- **Dropping unsold products.** They join products to sales the plain way, so a product with no sales disappears. Ask: "Plum jam was never sold. Does it have a row in your result?" Let them run `no-sales-item`.
- **Every price for every sale.** They match prices by item_code alone, so a sale gets the old price and the new one. Ask: "How many rows does one sale become after you join the prices?" Let them run `unequal-units`.
- **Testing the day in a filter.** They left join everything, then test the day in WHERE, so a product with no sales is dropped after all. Ask: "What is sold_on for a product with no sales, and does your test keep that row?" Let them run `no-sales-item`.
- **Leaving out the end days.** They test the day with > and <. Ask: "A sale is on the last day of a period. Does it find that period's price?" Let them run `boundary-dates`.
- **Averaging prices, not units.** They take the plain average of the prices. Ask: "One sale is a single unit and another is nine units. Should each price count the same?" Let them run `unequal-units`.
- **NULL where 0 belongs.** They keep the unsold product but leave its empty division as it is. Ask: "What do you get when there is nothing to add up, and what should the row show?" Let them run `no-sales-at-all`.

## Prerequisites

- Joining two tables on a shared column, and what a join does with a row that has no match.
- A join condition with more than one test, such as a range of dates.
- Grouping rows and adding up a column in each group.
- NULL: arithmetic and comparisons with it give NULL, and a sum over nothing but NULLs is NULL.
