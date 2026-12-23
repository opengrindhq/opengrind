## Pattern

Listing everyone who appears in one role, with a count of how often they appear in another. The running example is a hiking club with six lifts and four members: 21, 34, 47 and 60.

## Key insight

`driver_member` decides who is listed, and `passenger_member` decides what is counted. Make each into a short list with one row per member: the drivers once each, and the lifts taken per passenger. Matching two such lists can't multiply a count. Keep every driver in the match, and turn a missing count into 0.

## Questions that lead there

1. Look at the six lifts. Who drove, how many lifts did each driver take, and why is 60 not in the answer? (picture: meet)
2. Member 21 drove three lifts and took two. If each lift driven is matched to each lift taken, how many rows come back? (picture: multiplied)
3. The same match gives 47 the right count. Why, and what should be true of each driver before we match? (picture: multiplied)
4. How do you list each driver once, and which column do you read? (picture: who-drove)
5. How do you count the lifts each member took, without looking at who drove? Does lift 106 count for 47? (picture: count-seats)
6. Match the counts to the drivers. Which driver has no arrow, and what does a plain join do with that driver? (picture: attach)
7. How would you keep 34, and what stands where the count should be? How does it become 0? (picture: zeros)
8. Could you count for each driver without a join? What does a count of no rows give, and why does counting rows after a left join give 1? (picture: nothing-to-count)
9. Suppose each lift became two rows, one per seat. How would one grouping find both who drove and how many lifts they took? (picture: role-rows)

## Traps

- **Matching lifts to lifts.** The query joins the table to itself and counts the matches, so a count grows with the lifts driven. Ask: "A member drove four lifts and sat in three. How many rows does that make?" Let them run `many-rides-both-roles`.
- **Losing drivers who never sat.** A plain join drops a driver with no count. Ask: "What should a driver who was never a passenger show, and are they in your result?" Let them run `driver-never-passenger`.
- **A 1 where 0 belongs.** The query keeps every driver with a left join, then counts rows, so the NULL row counts too. Ask: "How many rows does a driver with no match have after the join?" Let them run `driver-never-passenger`.
- **Leaving out self-lifts.** The query skips a lift whose driver is also its passenger. Ask: "The task counts that lift. Does your query?" Let them run `self-ride`.
- **Listing passengers instead of drivers.** The query groups by passenger only, so members who never drove appear. Ask: "Which column decides who belongs in the answer?" Let them run `passenger-never-driver`.

## Prerequisites

- Listing the different values of a column.
- Grouping rows and counting the rows of each group.
- Matching rows of two lists on a shared id, and what a join does with a row that has no match.
- NULL: it stands for a missing value, and it is not 0.
