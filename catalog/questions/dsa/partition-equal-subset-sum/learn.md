## Pattern

Deciding whether some group of numbers reaches an exact total, by building up the totals that can be reached.

## Key insight

A split is possible exactly when one group can reach half of the total. Track which totals the numbers so far can reach. Each new number extends every reachable total by itself, and totals above the half are never needed, so the work stays bounded.

## Questions that lead there

1. If a split exists, how big is each group's total? Can you know that before looking at any group?
2. An odd total fails at once. Why?
3. Take two numbers. Which totals can you make from them alone?
4. Add a third number. Which totals gain a new way to be made?
5. Do you need to remember which numbers make a total, or only whether it can be made?
6. In what order should you update the totals, so that one number is not used twice?

## Traps

- **Sorting from big to small and filling the lighter group.** Ask whether the lighter group always ends with a fair share. Let them run `greedy-trap`.
- **Checking only that the total is even.** Ask whether an even total guarantees a split. Let them run `even-no-split`.
- **Updating the sums from small to large.** Ask whether one number can then build on itself. Let them run `number-reuse`.
- **Missing a number that is exactly the target.** Ask whether one number can be a whole group on its own. Let them run `equal-pair`.

## Prerequisites

- Lists and loops over them.
- Sums, and what makes a number even or odd.
