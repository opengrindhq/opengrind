## Pattern

Taking items in a fixed order while a limit allows, then a second group against whatever is left.

## Key insight

Sort each grade from cheapest to most expensive and add the salaries in that order. Because the total only grows, the hired candidates are exactly the cheapest ones up to the first that overflows. Juniors are then judged against the money the seniors left, not against the full budget.

## Questions that lead there

1. In the example, which senior is hired first, and which second? How much is spent after both?
2. The third senior costs 52000. Can you still hire them? What would that do to the seniors' spend?
3. Once one senior does not fit, should you look further down the list for a cheaper one? What does the statement say about that?
4. How much money is left for juniors after the senior round? Is that the same as the full budget?
5. For a junior, what sum must fit inside the money left? Which earlier juniors belong in that sum?
6. A grade has no candidate who fits. What should the answer still show for that grade?
7. If you sort each grade once, what single pass over that sorted list would give you both counts?

## Traps

- **Full budget for juniors.** They test juniors against 100000 instead of the money left. Ask: After the seniors spend 90000, how much can the juniors spend? Run `junior-leftover`.
- **Stopping one short.** They use a strict less-than, so a total that lands exactly on the budget is dropped. Ask: If two seniors together cost exactly the budget, is that within budget? Run `exact-budget-hit`.
- **Tied salaries.** They add up only candidates strictly cheaper than the current one, so equal salaries are miscounted. Ask: When four candidates cost the same, how much should the fourth one's sum include? Run `equal-salary-ties`.
- **Empty grades.** They count hires with a grouping, so a grade with no hires disappears from the result. Ask: What comes back for seniors if none of them fits? Run `senior-too-expensive`.

## Prerequisites

- Window sums with ORDER BY, or an equivalent way to add up rows in order.
- Filtering rows with WHERE on a computed column, using a WITH clause.
- Counting rows with COUNT, including the zero case.
- Combining two result rows with UNION ALL.
