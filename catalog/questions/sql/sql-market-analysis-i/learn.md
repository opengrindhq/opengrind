## Pattern

Count related rows for every item in a list, where some items have no related rows at all. Every item must still appear.

## Key insight

Let the year test decide which orders count, never which customers appear. Every customer stays in the answer, and a customer with no matching order simply shows 0.

## Questions that lead there

1. How many rows should the answer have, and which table do they come from?
2. Look at Ana, Ben and Dev in the example. Which of them should appear, and what should each count be?
3. Ben's only order is in 2020. If the year test removes that order, what is left of Ben?
4. Dev has no orders at all. How can the join still give Dev a row, and what is in that row's order columns?
5. Which value tells you a row is a real order, so that you count only those?
6. The year test has to sit somewhere. Which place lets it choose orders without ever removing a customer?

## Traps

- **The year test in the WHERE clause.** They filter to 2019 after joining, and customers with only other-year orders vanish. Ask: "What is left of Nia once her orders from other years are filtered out?" Let them run `only-one-active-in-2019`.
- **Patching the WHERE clause.** They see Dev missing and add "or the order date is empty". Customers who do have orders, just not in 2019, still vanish. Ask: "Ida has orders, none in 2019. What does the patched test do with her?" Let them run `only-other-years`.
- **A range that reaches into 2020.** They write a range that ends on 2020-01-01. Ask: "Does an order placed on the first day of 2020 belong to 2019?" Let them run `year-boundaries`.
- **Counting rows instead of orders.** A customer with no match still leaves one row, so counting rows gives 1. Ask: "What does a customer with no orders look like after the join, and what does counting rows give?" Let them run `no-orders-at-all`.

## Prerequisites

- Joining two tables, and knowing which rows survive a join.
- The difference between a condition in the join and a condition in WHERE.
- Counting a column versus counting rows.
