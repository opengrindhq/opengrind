## Pattern

Comparing each period with the one just before it, when some periods have no rows: total each period, then match the totals with themselves one period earlier.

## Key insight

"The year before" is a calendar year, not the row above. Total each item's years first. Then look for the same item's total at the year minus one, and keep the row when there is none. The growth is then NULL, because there is nothing to compare with.

## Questions that lead there

1. Look at the pencil rows. In which years was pencil bought, and which year is missing? (picture: purchases)
2. Pencil has two purchases in 2022. What must happen to them before we can compare 2022 with another year? (picture: totals)
3. Pencil's 2024 total needs an earlier total beside it. Which year does the row above show, and which year does the question ask for? (picture: row-above)
4. Each total looks for one partner. What two things must be true of that partner? (picture: match)
5. Chalk was bought in 2023. Why can't pencil's 2024 use that total? (picture: match)
6. Three totals found no partner. What does a plain join do with them, and what does the question want? (picture: kept-or-lost)
7. Pencil's total fell from 2024 to 2025. What is the change, and which of the two totals do we divide it by? (picture: growth)
8. What does the same sum give when the earlier total is NULL? (picture: growth)
9. The answer shows totals with two decimals. Which totals should the growth use, those or the exact ones? (picture: round-early)
10. What would a reader think if pencil's 2024 growth said 0? And if its 2025 growth had no minus? (picture: answer)

## Traps

- **Comparing with the row above.** The query reads the previous row within the item, which can be two or more years back. Ask: "For pencil's 2024 row, which year does the row above show?" Let them run `missing-year`.
- **Growth of 0 for a first year.** The NULL is swapped for 0, which says spend stayed the same. Ask: "Is growth from nothing a number, or is it unknown?" Let them run `single-row`.
- **Losing the sign of a fall.** The size of the change is kept and its direction is dropped. Ask: "In marker's 2024 row, did spend go up or down?" Let them run `spend-falls`.
- **Rounding the totals first.** The growth is then worked out from totals that have already moved a little. Ask: "Does your growth use the exact totals, or the ones you show?" Let them run `unrounded-totals`.

## Prerequisites

- Grouping rows and adding up each group.
- Taking the year out of a text date.
- Matching rows of a table with other rows of the same table, and what a join does with a row that has no match.
- Percentage change, and NULL in arithmetic.
