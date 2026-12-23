## Pattern

Count related rows for every item in a list, when only some of the related rows count and some items have none: a left join with the extra test inside it, one group for each item, and a count of the matched rows.

## Key insight

The year test decides which orders count, never which customers appear. So it goes in the join condition, beside the match on the customer id. A customer with no order in 2019 then keeps a row with NULL in the order columns, and counting order ids gives 0 for that row.

## Questions that lead there

1. How many rows should the answer have, and which orders belong to Ana, Ben, Chloe and Dev? (picture: meet)
2. If we join the two tables the plain way, who is missing? What should the join do for a customer with nothing to match? (picture: kept-or-lost)
3. Look at each joined row and ask whether its order is from 2019. What do you say for Ben, and what for Dev? (picture: where-or-on)
4. The test runs after the join and keeps only the rows with a yes. What is left of Ben? (picture: where-or-on)
5. Where else could the test go, so that it chooses orders and never removes a customer? (picture: where-or-on)
6. We want one row for each customer. What does counting rows give Dev, and what should Dev show? (picture: count-orders)
7. Which column tells a real order from an empty row, and what does counting that column give? (picture: count-orders)
8. Pia ordered on the first day of 2020. Which end of the range decides whether that order counts? (picture: year-ends)
9. Read the final rows aloud. Does every customer appear exactly once, in order of id? (picture: result)

## Traps

- **The year test in the WHERE clause.** They filter to 2019 after joining, and customers with no order that year vanish. Ask: "What is left of Nia once the orders from other years are filtered out?" Let them run `only-one-active-in-2019`.
- **Patching the WHERE clause.** They see a customer missing and add "or the order is NULL". Customers who do have orders, just not in 2019, still vanish. Ask: "Ida has orders, none in 2019. Is any of Ida's joined rows NULL?" Let them run `only-other-years`.
- **Counting rows instead of orders.** A customer with no match still has one row, so counting rows gives 1. Ask: "What does Kai's row look like after the join, and does your count include it?" Let them run `no-orders-at-all`.
- **A range that reaches into 2020.** They write a range that ends on 2020-01-01. Ask: "Does an order placed on the first day of 2020 belong to 2019?" Let them run `year-boundaries`.

## Prerequisites

- Matching rows from two tables by a shared id, and what a join does with a row that has no match.
- The difference between a condition in the join and a condition in WHERE.
- Grouping rows and counting within each group.
- NULL: a comparison with it is never true, and counting a column skips it.
