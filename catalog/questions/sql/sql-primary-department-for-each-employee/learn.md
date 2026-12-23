## Pattern

One row for each group, where a flag decides which row it is, except in a group with only one row.

## Key insight

The flag alone is not enough. A member with several postings uses the one flagged 'Y', but a member with one posting uses it whatever the flag says. So a posting stays when it is flagged, or when its member has no other posting. Finding those members takes a count for each member.

## Questions that lead there

1. Look at members 15 and 16. Which unit is home for each, and what decided it? (picture: meet)
2. If you keep only the rows flagged 'Y', how many rows come back, and who is missing? (picture: flag-test)
3. Member 15's row is flagged 'N', and so is one of member 13's. Why should one stay and the other go? (picture: flag-test)
4. Can you tell from one row alone that it is a member's only posting? What would you have to count? (picture: only-posting)
5. Once each member has a count, how do you keep just the members with one posting? (picture: only-posting)
6. You now have two tests for each posting. Must a row pass both, or is one enough? (picture: either-test)
7. Member 14 passes both tests. How many rows does member 14 get, and why? (picture: either-test)
8. What if you wrote one query for each rule and put the results together? (picture: glued)
9. Suppose you make one group for each member first. What goes wrong if you take the largest unit name? (picture: last-name)
10. How could the flag decide which unit the group returns? (picture: one-group)

## Traps

- **Filtering on the flag alone.** A member whose only posting is flagged 'N' is lost. Ask: "What does your filter do with member 7, who has one posting?" Let them run `single-unit-unflagged`.
- **Adding two lists together.** Flagged rows and only postings are joined with `UNION ALL`, so a member who fits both rules comes back twice. Ask: "Which list is member 14 in?" Let them run `mixed-flags`.
- **Choosing the unit by name.** The query groups by member and takes the largest unit name, so the flag is never read. Ask: "What decides which unit comes back?" Let them run `flag-not-last-name`.
- **Returning every posting.** A member with several postings gets several rows. Ask: "How many rows should a member with four postings get?" Let them run `many-postings`.

## Prerequisites

- Filtering rows with `WHERE`, and what `OR` keeps.
- Grouping rows with `GROUP BY` and counting each group.
- Filtering groups with `HAVING`.
- Using the result of one query as a list inside another.
- For the second approach: `CASE`, and that `MAX` skips NULL.
