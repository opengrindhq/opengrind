## Pattern

A share of a whole for each group, where each member counts once and the whole comes from a separate table.

## Key insight

Each contest's percentage is the number of different bakers who entered it, divided by the number of bakers in the bakers table, not the number of entry rows. The division must keep its decimal part before the rounding.

## Questions that lead there

1. In the example, contest 20 has three entry rows. How many different bakers do those rows come from?
2. Which table tells you the total number of bakers, and does that table include a baker who never entered anything?
3. Di entered contest 20 twice. Does that make Di two entrants, or one?
4. In the example the percentages are whole. If one baker of three entered a contest, what would you expect to see, and what would your query return?
5. Where in the calculation should the multiplication by a hundred and the rounding happen, and why?
6. When two contests have the same percentage, which contest should the statement put first?

## Traps

- **Counting entry rows.** They count rows, so a baker who entered twice counts twice. Ask: Contest 20 has three rows, so how many people entered it? Run `duplicate-registration`.
- **Total from the entrants.** They take the total from the bakers who appear in contest_entries. Ask: Cy never entered anything. Is Cy one of the bakers the statement divides by? Run `never-registered`.
- **Whole-number division.** They divide two counts and lose the fraction. Ask: What type does the result have when both sides are whole numbers? Run `rounding-third`.
- **Tie order.** They sort tied contests by contest id from highest to lowest. Ask: Two contests both reach 50. Which id does the statement put first? Run `tied-percentage`.

## Prerequisites

- Grouping rows with GROUP BY and one aggregate per group.
- Counting different values inside a group, and why repeats matter.
- Scalar subqueries that return one number for the whole query.
- Decimal versus whole-number division, and ROUND to two decimals.
