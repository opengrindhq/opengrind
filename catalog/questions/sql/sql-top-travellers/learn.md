## Pattern

Totals per person, where some people have no rows at all and must still appear.

## Key insight

Start from every pass holder, not from the journeys. Attach each holder's journeys by holder id, add them up per holder id, and show 0 when nothing was added. The name is for display and for ordering ties, not for telling holders apart.

## Questions that lead there

1. In the example, what is Ana Lima's total, and which journey rows add up to it?
2. Suppose a holder has no journeys at all. Which rows of your result show that holder, and what does the sum look like there?
3. If you start from the journeys table, which holders can disappear?
4. Two holders are both called Priya Nair. What in the table tells them apart, and what should the total be grouped by?
5. What does adding up zero numbers give you, and how would you show that as 0?
6. Once each holder has one total, how would you order two holders whose totals are equal?

## Traps

- **Empty total.** They keep every holder but sum with no default, so a holder with no rides shows a blank total instead of 0. Ask: What does your total show for Ben Ortiz, who has no journeys in this table? Run `no-rides`.
- **Merged names.** They group by name, so two people called Priya Nair become one row. Ask: How many rows should there be for the two Priya Nair holders, and what are their totals? Run `same-name`.
- **Unstable ties.** They sort by total only, so holders with equal totals come back in any order. Ask: In what order do Bea Tran, Dan Moss and Eve Kato appear, and what decides it? Run `tied-totals`.
- **Empty table.** They return a row, or fail, when there are no pass holders at all. Ask: What should the result show when pass_holders has no rows? Run `empty-holders`.

## Prerequisites

- Joining two tables and keeping rows that have no match.
- Grouping rows and adding up the values in each group.
- Replacing a missing value with a default.
- Sorting by two columns, one of them descending.
