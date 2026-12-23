## Pattern

Picking a fixed place, such as the second, from each group's rows, with a fallback for a group that is too small.

## Key insight

Number each member's check-ins from the latest down. The second most recent is then the row in place two. A member with one check-in has no place two, so a second rule keeps the only row of a list of one. Every member matches exactly one of the two rules.

## Questions that lead there

1. Look at the three members (picture: desk). Which check-in should come back for each of them, and what is different about member 1?
2. Suppose we take the newest check-in of the whole gym as the cutoff for everyone. Which check-in does member 3 get, and why is it wrong? (picture: one-cutoff)
3. What would give each member a list of their own, with the latest at the top? Once each list is numbered, what does place two mean? (picture: lists)
4. Why must the filter on the place sit in a second query? (picture: second-only)
5. If we keep only place two, which member disappears, and why? (picture: second-only)
6. What does each row need to know so that we can spot a list of one? Can any member match both rules, or neither? (picture: list-size)
7. Should place two count only for members with more than two check-ins? Try it on member 2. (picture: strict-guard)
8. Without numbering, how could you find a member's latest check-in, then the one before it? What do you get for member 1? (picture: without-places)

## Traps

- **Dropping the single check-in.** The candidate keeps only place two. Ask: "What is in place two for a member who came in once?" Let them run `one-activity-member`.
- **Asking for more than two.** The candidate keeps place two only for members with more than two check-ins. Ask: "Which check-in is second most recent for a member with exactly two?" Let them run `exactly-two-member`.
- **One cutoff for everyone.** The candidate compares every member with the newest time in the table. Ask: "Whose check-in is that cutoff, and what does it do to a member who stopped coming earlier?" Let them run `several-members-dates`.

## Prerequisites

- Grouping rows by one column, and why a group collapses to one row.
- Sorting rows from latest to earliest.
- What a window function is, at least in outline.
- Reading from a named query made with `WITH`.
