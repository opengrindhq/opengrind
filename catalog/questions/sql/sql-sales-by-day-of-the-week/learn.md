## Pattern

Grouped totals reshaped into one column per weekday, where every group must appear even when it has no matching rows.

## Key insight

Start from every category, so none drops out, then give each weekday its own total. A weekday with no matching lines must show 0, not nothing.

## Questions that lead there

1. In the example, what should Candles show on Tuesday, and which order line gives that number?
2. Mugs has no orders on Tuesday in the example. What should that cell hold, and why?
3. Which date in the example falls on a Monday? How would you tell the weekday from the date text alone?
4. If an item was never ordered, what should its category still show in the answer?
5. If you join the items to the orders and keep only matched lines, which categories could go missing?
6. How would you total every weekday in one pass over the order lines, with one column for each?
7. When nothing matches a weekday, what makes that cell show 0 instead of empty?

## Traps

- **Dropped quiet categories.** They join items to orders and lose any category whose items were never ordered. Ask: "Vases has one item that nobody ever ordered. Does Vases still belong in the answer?" Run `empty-category`.
- **Blank quiet days.** They sum a weekday with no lines and get an empty cell. Ask: "What does a sum over zero order lines give, a number or nothing?" Run `silent-weekday`.
- **Shifted weekdays.** They use the raw day number, which counts Sunday as 0, and so put Sunday orders under Monday. Ask: "Which day number does a Sunday date produce, and which column does that land in?" Run `weekday-order`.
- **Collapsed repeats.** They count one order per weekday, or keep only the first date. Ask: "How many Mondays are in the Mugs orders, and do all of them add to the Monday column?" Run `repeated-weekday`.

## Prerequisites

- Grouping rows with GROUP BY and summing within each group.
- Choosing a value with CASE, based on a condition.
- Joining two tables on a shared column, and what a join keeps or drops.
- Reading the weekday from a date stored as text.
