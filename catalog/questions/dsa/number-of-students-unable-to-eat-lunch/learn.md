## Pattern

Play the process out, then replace it with counts once the order stops mattering.

## Key insight

If anyone in line wants the top sandwich, it will be taken, wherever they stand. So only how many students want each kind matters. The first sandwich that nobody left wants ends lunch.

## Questions that lead there

1. Show `question`. What does the front student do with the top sandwich, and what happens next?
2. How would you play this out in code? What do you need to keep? Show `turns`, then step through it.
3. When can you be sure that nobody will ever take the sandwich on top?
4. Why must the refusals start again when a sandwich is taken?
5. Suppose one student in line wants the top sandwich. Does it matter where they stand?
6. So what is the least you need to know about the line? Show `groups` at its start.
7. What does each sandwich do to the two groups? Step through `groups`.
8. When a group is empty and its sandwich is on top, who can still eat? How many are left?

## Traps

- **Stopping at the first refusal.** Ask what happens to the student who steps aside. Let them run `rotate-past-mismatch`.
- **Comparing totals.** Ask whether the order of the sandwiches changes who gets stuck. Let them run `stuck-after-kind-runs-out`.
- **Never starting the refusals again.** Ask how many students have refused the new top sandwich. Let them run `example-4`.
- **Leaving a count as it was after a sandwich is taken.** Ask how many still want that kind. Let them run `example-4`.

## Prerequisites

- Adding to the back of a list and taking from the front.
- Counting items of each kind in one pass.
