## Pattern

Picking one value from a ranked list, where ties and short lists must still give a sensible answer.

## Key insight

Places count different amounts, not people. Two deckhands on the top rate take one place, so second place is the next lower amount. When that place is empty, the answer is still one row, holding NULL.

## Questions that lead there

1. On the example, which rate is the top one, and who is paid it?
2. Who is paid the next lower rate? Is it the same amount as the top one?
3. If Ines had also been paid 18, would the second place change? Why or why not?
4. On the tie example, how many different rates are there, and which one is second?
5. On the single-deckhand example, is there a second place at all? What should the result hold then?
6. If the table is empty, should the result have zero rows or one? What should the cell hold?
7. How could you put the different rates in order from highest to lowest, so the second place is easy to reach?

## Traps

- **Counting the top rate twice.** A shared top rate fills two places. Ask: "In the tie example, is 20 the second place?" Let them run `tie-at-top`.
- **Returning zero rows when there is no second place.** The answer then has no row at all. Ask: "What should the result hold when only one amount exists?" Let them run `one-distinct-rate`.
- **Missing the all-equal table.** Every deckhand is paid 12, yet the answer is not 12. Ask: "Is there a second place when everyone earns the same?" Let them run `all-equal-rates`.
- **Forgetting the empty table.** No rows at all still needs one answer row. Ask: "What is the answer when there are no deckhands?" Let them run `empty-table`.

## Prerequisites

- Sorting rows with ORDER BY, highest first.
- What DISTINCT does to a column of values.
- A subquery that returns one value in one cell.
- How a query behaves when no rows match.
