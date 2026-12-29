## Pattern

Sort and join the intervals into groups, then slide a window over the groups. Both of its ends only move right.

## Key insight

To join a run that starts at group `i`, the new interval does best starting where group `i` ends. Every group that starts within `k` of that end is joined. The next group ends further right, so it reaches at least as far, and the run's right end never goes back.

## Questions that lead there

1. Show `question`. How many groups are there before we add anything?
2. How would you find the groups in a long list? Show `make-groups`, then step through it.
3. At the bar that sits inside a group, which end should the group keep?
4. Could one new interval join two groups and skip a group between them?
5. Say the first group you join is group 1. Where should the new interval start to get as far right as it can?
6. So how many places are worth trying? Show `try-starts`, then step through it.
7. If the best run holds four groups, how many groups go away?
8. Look at two neighbouring rows of the grid. What do you notice about the green cells?
9. Why must a group in reach from one start be in reach from the next?
10. So where can the checks begin for the next start? Show `slide`, then step through it.
11. What if the next group is too far even on its own? Look at group 4.

## Traps

- **Leaving out a gap of exactly k.** Ask whether an interval from 1 to 3 touches both 0 to 1 and 3 to 4. Let them run `exact-gap`.
- **Checking each gap alone.** Four points, ten apart, and a new interval ten long. Ask how many gaps it can cross at once. Let them run `rising-spread`.
- **Copying the new end while grouping.** A short interval inside a long one must not pull the group's end back. Let them run `nested-cover`.
- **Keeping touching intervals apart.** Ask whether 1 to 2 and 2 to 3 share a point. Let them run `touching-chain`.
- **Skipping the sort.** The list can come in any order. Let them run `falling-spread`.

## Prerequisites

- Sorting a list of pairs by their first value.
- Joining overlapping intervals in one pass.
