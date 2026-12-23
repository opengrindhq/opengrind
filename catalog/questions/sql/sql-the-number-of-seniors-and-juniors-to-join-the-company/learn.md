## Pattern

Take items in a fixed order until a limit is reached, then start a second list on whatever is left.

## Key insight

A query can't stop partway down a list, but it can give each row the cost of hiring everyone up to it. That running total only grows. So one test, "at most the limit", keeps exactly the people hired before the money ran out. The juniors' limit is the budget minus what the hired seniors cost.

## Questions that lead there

1. Look at the candidates (picture: candidates). Who is hired first, and who after that? Which grade has to be finished before the other can start?
2. Put each grade in hiring order. What would it cost to hire the first two seniors? What about all three? (picture: totals)
3. Applicant 1 takes the seniors' total over the budget. Could anyone further down the list still fit? Why does that let one test do the job of stopping? (picture: senior-round)
4. How much money is left for the juniors? What goes wrong if they are tested against the full budget? (picture: junior-round)
5. Applicants 2 and 5 cost the same. If the window is ordered by salary alone, what total does each of them get? What puts one before the other? (picture: same-salary)
6. Two seniors together cost exactly the budget. Should the second one be hired, and which comparison says so? (picture: exact-fit)
7. In another table, no senior fits. What does SUM give over no hired seniors? What would that do to the juniors' limit? (picture: empty-sum)
8. In that same table, what does a count by group return for seniors, and what should it say? (picture: no-seniors)
9. Read the finished counts against the tested rows. Which limit did each grade use? (picture: counts)

## Traps

- **Full budget for juniors.** The candidate tests the juniors against 100000 again. Ask: "After the seniors spend 90000, how much can the juniors spend?" Let them run `junior-leftover`.
- **One total for a tie.** The candidate orders the window by salary alone, so two people on one salary share a total that includes both. Ask: "When two juniors cost the same, what total does the first of them get?" Let them run `tie-at-the-cut`.
- **Stopping one short.** The candidate writes "less than", so a total that lands exactly on the budget is dropped. Ask: "If two seniors together cost exactly the budget, is that within the budget?" Let them run `exact-budget-hit`.
- **An empty sum.** The candidate subtracts the SUM of the hired seniors' salaries with no COALESCE, so the limit is NULL when no senior is hired. Ask: "If no senior fits, what does SUM give, and how much can the juniors spend?" Let them run `senior-too-expensive`.
- **A missing grade.** The candidate counts the hires by group, so a grade with no hires has no row. Ask: "What comes back for seniors if none of them fits?" Let them run `senior-too-expensive`.

## Prerequisites

- What a window function is, at least in outline, and SUM with ORDER BY inside OVER.
- Naming a step with WITH, and filtering in the step that reads it.
- COUNT and SUM over no rows: one gives 0, the other gives NULL.
- Stacking two results with UNION ALL.
