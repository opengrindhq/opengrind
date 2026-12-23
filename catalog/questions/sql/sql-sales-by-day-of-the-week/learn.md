## Pattern

A pivot: grouped totals turned into one column for each weekday, where every group must appear even when it has nothing to add.

## Key insight

The items decide which categories appear, so start from them and keep every one with a left join. Each day column takes a row's quantity only when the row's date falls on that day, and grouping adds the column up. The day numbers start at Sunday, and a sum over nothing is NULL, so both need care.

## Questions that lead there

1. Here are the items and the order lines. Which categories should have a row in the answer, and which one has no orders? (picture: shop)
2. If we join the two tables the plain way, which category is missing, and can a later clause bring it back? (picture: which-join)
3. What should the join do with an item that has no order line, and which table should it start from? (picture: which-join)
4. A row has a date, not a weekday. SQLite's `strftime` with `'%w'` gives the day as a number: which day would you say 0 is, and how would you check? (picture: day-number)
5. If we take 0 to mean Monday, where do the units Candles sold on a Sunday end up? (picture: day-number)
6. We want a monday column. What should a Monday row put in it, what should a Tuesday row put in it, and how does a `CASE` say that? (picture: spread)
7. Mugs sold on two different Mondays. How do those two rows become one cell? (picture: spread)
8. What does a sum give when a column holds nothing but NULLs, and what does the question want there? (picture: quiet-days)
9. Read the final rows aloud. Is every category there, and in what order? (picture: result)

## Traps

- **Dropped categories.** The query joins the plain way, so a category that was never ordered is lost. Ask: "Vases has one item that nobody ever ordered. Does Vases still belong in the answer?" Let them run `empty-category`.
- **Blank quiet days.** A day with no orders is summed as it is, and the cell comes out empty. Ask: "What does a sum over nothing give, a number or NULL?" Let them run `silent-weekday`.
- **Shifted weekdays.** The day number is taken to start at Monday, so a Sunday order lands under monday and every day moves along by one. Ask: "Which day number does a Sunday date give, and which column does it land in?" Let them run `weekday-order`.
- **One date for each weekday.** The query groups by date, or keeps only one Monday, so the Mondays are not added together. Ask: "How many Mondays are in the Mugs orders, and do all of them count?" Let them run `repeated-weekday`.

## Prerequisites

- Grouping rows and adding up within each group.
- Matching rows from one table to another by a shared id, and what a join does with a row that has no match.
- Choosing a value by a condition with CASE.
- NULL: a sum skips it, and a sum over nothing but NULLs is NULL.
