## Pattern

Picking a fixed position, such as the second, from the rows of each group, with a fallback when a group is too small.

## Key insight

Give each member's check-ins a place, counting from the latest down. Then the second latest is simply the row in place two. A member with one check-in has no place two, so that member needs its own rule.

## Questions that lead there

1. Take member 1 in the example. List their check-ins from latest to earliest. Which one should come back?
2. For any check-in, how can you tell how many later check-ins the same member has?
3. Suppose a member in the example had only one check-in. What should the answer be for them, and which rule would pick it?
4. If you keep only the row in second place, which members disappear from the result?
5. Does a member's latest check-in depend on any other member's check-ins at all?
6. Member 3 in the example has four check-ins. Which one comes back, and why is the newest time in the whole table the wrong reference for them?
7. Put your two rules together. How many rows come out for each member, and in what order?

## Traps

- **Dropping the single check-in.** They keep only place two. Ask what place two looks like for a member who has only one row. Run `one-activity-member`.
- **Treating two as the minimum.** They add a guard that wants more than two check-ins. Ask which check-in is second latest for a member with exactly two. Run `exactly-two-member`.
- **Using one cutoff for everyone.** They compare each member with the newest time in the table. Ask whose latest check-in sets the cutoff in their query. Run `several-members-dates`.

## Prerequisites

- Grouping rows by one column.
- Sorting rows by time within a group.
- Comparing text dates, which sort in time order.
- Handling a group that has too few rows.
