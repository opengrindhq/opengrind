## Pattern

A total for each person, when some people have no rows to add up and must still appear: a left join, a group for each id, a sum, and a 0 where the sum is empty.

## Key insight

One row of the answer is one person, so the pass holders table decides who appears. Start from it and keep every holder with a left join. Group by the holder's id, because two people can share a name. A sum over no journeys is NULL, so show 0 instead. Then sort by total, and by name where totals are equal.

## Questions that lead there

1. Four pass holders and four journeys: which journeys belong to the first Priya Nair, and who has none? (picture: meet)
2. Two rows say Priya Nair. How do you know they are two people? (picture: meet)
3. If we join the two tables the plain way, who is missing from the result, and why? (picture: kept-or-lost)
4. Which table should the join start from, and what should it put beside Ben Ortiz, who has nothing to match? (picture: kept-or-lost)
5. We have a row for each journey but want one for each person. What would you group by? (picture: one-bucket-each)
6. Group by name and add up. Whose total is the Priya Nair row? (picture: one-bucket-each)
7. Ben's group has no distance in it. What does the sum give, and what should the answer show? (picture: zero-for-none)
8. Two people have the same total. If you sort by total alone, who comes first? (picture: settle-ties)
9. Read the final rows aloud. Does every person appear exactly once, and does every tie have a rule? (picture: settle-ties)

## Traps

- **A person left out.** A plain join gives rows only where a holder and a journey match, so someone with no journeys vanishes. Ask: "How many pass holders are there, and how many rows came back?" Let them run `no-rides`.
- **A blank where 0 belongs.** The left join keeps every holder, but the sum has no default, so someone with no journeys shows an empty total. Ask: "What does your total show for a person who never travelled?" Let them run `no-rides`.
- **Two people in one row.** The query groups by name, so two holders who share a name are added together. Ask: "How many people are called Priya Nair, and how many rows do you have for them?" Let them run `same-name`.
- **Ties in no fixed order.** The query sorts by total only, so equal totals come back in any order. Ask: "Three people have the same total. What decides who comes first?" Let them run `tied-totals`.

## Prerequisites

- Matching rows from two tables by a shared id, and what a join does with a row that has no match.
- Grouping rows and adding up the values in each group.
- NULL: a sum skips it, and a sum with nothing to add is NULL.
- Sorting by two columns, one of them descending.
