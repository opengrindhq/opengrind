## Pattern

Comparing each period with the period before it, when some periods have no data at all.

## Key insight

Add up each year for each item first. Then compare each year with the calendar year just before it, not with the row above. A missing year then gives nothing to compare with, so the growth is unknown rather than wrong.

## Questions that lead there

1. In the example, what is the notebook's total for 2023, and what is its total for 2024?
2. Which year in the example has nothing before it to compare with, and what should its growth be?
3. Is each purchase row the right thing to compare, or should the purchases of a year come first?
4. Suppose an item was bought in 2023 and 2025 only. Which year should 2025 compare with?
5. If the row above the 2025 line shows 2023, is that the year before 2025? Why or why not?
6. When spend falls from one year to the next, what sign should the growth carry?
7. Once each item has one total per year and the total of the year before beside it, what arithmetic gives the growth, and how many decimals should it show?

## Traps

- **Comparing with the row above.** The row above can be a year back, when a year is missing. Ask: 'For the 2025 pencil row, which year does the row above show?' Run `missing-year`.
- **Growth for the first year.** There is nothing before it to compare with. Ask: 'Is growth from nothing a number, or is it unknown?' Run `single-row`.
- **Losing the sign of a fall.** The size of the change is kept and the direction is dropped. Ask: 'In the marker's 2024 row, did spend go up or down?' Run `spend-falls`.
- **Comparing purchase rows.** Each purchase is treated as a year of its own. Ask: 'How many rows does paper give for 2023, and how many should it give?' Run `same-year-purchases`.

## Prerequisites

- Grouping rows by a year taken from a text date.
- Matching a value with a value from another row of the same table.
- Percentage arithmetic, and the difference between a fall and a rise.
- Rounding a decimal with ROUND.
