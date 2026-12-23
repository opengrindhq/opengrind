## Pattern

Finding rows in one table that have no partner in another, when NULL can appear on both sides. The running example is a cooking school with three pupils. Ana's group exists, Ben's number is in no group row, and Cal has no group yet. One of the two course groups is a draft with no number.

## Key insight

To show that something is missing, look for it and check that nothing was found. A NULL is never equal to anything, so a draft group hides nobody. For the same reason a pupil with no number also finds nothing, and needs a test of their own.

## Questions that lead there

1. Look at the two tables (picture: find-lost). Which pupil should come back, and why not Cal?
2. Suppose we join the tables on `group_id` (picture: plain-join). Which pupils are left, and could a later filter bring Ben back?
3. Take one pupil at a time and compare their number with every group (picture: compare-numbers). What does a comparison with NULL give? How many groups does each pupil find?
4. Ben and Cal both find no group (picture: both-tests). What is different about them, and which test tells them apart?
5. Now put all the group numbers in one list and ask whether Ben's is not in it (picture: list-test). What does the NULL in the list do to the answer?
6. Take the NULL out of the list (picture: mended-list). Is it right now? What happens in a school whose only group is a draft?
7. Keep every pupil and put the matching group beside them (picture: left-rows). Which column shows that no group matched, and which pupil still has to go?

## Traps

- **Keeping only matches.** They join the tables with a plain join, then look for a missing group. Ask: "When a pupil's number has no course group row, does the join keep that pupil?" Let them run `dangling-reference`.
- **Returning unplaced pupils.** They return every pupil who finds no group. Ask: "This pupil has no number. Is their group missing, or were they never placed?" Let them run `unplaced-pupils`.
- **Testing against a list.** They check that the number is not in the list of all group numbers. Ask: "One item in the list is NULL. Can SQL say that the number differs from it?" Let them run `null-group-in-list`.
- **Mending only the list.** They take the NULLs out of the list but never check the pupil's own number. Ask: "If no group has a number, the list is empty. What does the test give for a pupil with no number?" Let them run `only-draft-groups`.

## Prerequisites

- Matching rows of two tables on a shared column.
- Knowing that a comparison with NULL gives NULL, and that `WHERE` keeps a row only when its test is true.
- Reading a query that sits inside another query's `WHERE`.
