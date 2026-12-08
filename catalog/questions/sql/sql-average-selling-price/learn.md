## Pattern

Summing money and units per group, where each record's price comes from a date range, and groups with no records must still appear.

## Key insight

Price each sale on its own day first. The average for a product is its total revenue divided by its total units. A product with no sales has nothing to add up, so it must still be listed, with 0.

## Questions that lead there

1. In the example, what is the average for Clover honey? Walk through it one sale at a time.
2. Which price applies to the sale on 1 June? How do you know from the start and end dates of each period?
3. Free-range eggs sold five units on 14 June. Which period covers that day, and does its last day count?
4. If you take the plain average of the unit prices, you get a different answer. Why does the number of units in each sale matter?
5. Suppose a product had no sales. What do the sums and the division give for it, and what should the answer show?
6. How would you attach each sale to exactly one price period, so no sale is counted twice or dropped?
7. Once each product is paired with its sales and their prices, what do you group by, and what do you divide?

## Traps

- **Dropping unsold products.** They join products only to sales, so a product with no sales disappears. Ask: "Plum jam was never sold. Does it appear in your result, and with what value?" Run `no-sales-item`.
- **Excluding period ends.** They check the sale day with strict comparisons. Ask: "A sale on 31 January is the last day of its period. Should it get that period's price?" Run `boundary-dates`.
- **Averaging prices instead of weighting.** They take the plain mean of the unit prices. Ask: "One sale is a single unit at 2.00 and another is nine units at 4.00. Should each sale count the same?" Run `unequal-units`.
- **No fallback for empty groups.** They divide by zero units, or show an empty cell. Ask: "If nothing was sold at all, what does your division return, and what should the cell show?" Run `no-sales-at-all`.

## Prerequisites

- Joining two tables on a shared column, and on a range of dates.
- Sums and division inside a grouped query.
- Rounding a number to a fixed number of decimals.
- Handling a missing value in a result.
