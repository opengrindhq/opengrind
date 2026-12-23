## Pattern

Counting rows into a fixed set of groups when some groups may have no rows and must still come back: a written list of the groups, a left join to the rows, and a count of a column.

## Key insight

Grouping the members can only give a row for a band somebody is in. So the bands come first, as a small list written in the query, and the members are attached to it. An empty band keeps its row, with NULL where a member would be, and counting `member_id` skips that NULL and gives 0.

## Questions that lead there

1. Five members and three bands: which band is each member in, and what should the row for high say? (picture: goal)
2. How would you turn an income into the name of its band, and which test does an income of exactly 30000 pass first? (picture: place)
3. Member 13 has a NULL income. Which of your tests is true for that member, and what does the CASE give then? (picture: place)
4. Suppose you swap the third test for an ELSE. Who ends up in high? (picture: place)
5. Now group the members by band and count. How many rows do you get, and which one is missing? (picture: group-members)
6. Why can't grouping the members ever make a row for high here? (picture: group-members)
7. Where else could the list of three bands come from? (picture: band-list)
8. When you attach the members to that list, what should happen to a band that matches nobody? (picture: band-list)
9. High now has one joined row with no member in it. What does counting rows say for high, and what could you count instead? (picture: count)
10. Could you write one small count for each band instead? What does a count with no grouping return when no row passes its filter? (picture: three-counts)
11. In that version, what does the average filter do with 30000 and 60000 if you write it with > and <? (picture: ends)

## Traps

- **Dropping empty bands.** The query groups the members, so a band with nobody in it has no row. Ask: "What comes back for a band with no members?" Let them run `no-high-members`, then `empty-table`.
- **Leaving out the ends.** The average range is written with > and <, so incomes of exactly 30000 and 60000 are in no band. Ask: "Which band does an income of exactly 30000 belong to?" Let them run `boundary-incomes`.
- **Counting undeclared incomes as low.** A missing income is treated as the smallest one. Ask: "Is a missing income below 30000?" Let them run `all-undeclared`.
- **ELSE for the last band.** The CASE ends with ELSE for high, so a member with a NULL income falls into it. Ask: "Which members end up in your ELSE?" Let them run `empty-high-and-undeclared`.
- **Counting the joined rows.** Every band is kept, but `COUNT(*)` counts the row of an empty band too and gives 1. Ask: "What is in the joined row of a band with no members?" Let them run `empty-high-and-undeclared`.

## Prerequisites

- Grouping rows and counting within each group.
- CASE: the tests are read in order, and the first true one wins.
- NULL: a comparison with it is never true, and a count of a column skips it.
- Matching rows of one table to another, and what a left join does with a row that has no match.
