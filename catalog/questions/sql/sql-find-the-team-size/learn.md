## Pattern

Write a group's total on every row of the group, without merging the rows.

## Key insight

The size belongs to the whole crew, but every member needs it on their own row. `GROUP BY` counts a crew and merges its rows away. A window function counts the same rows and keeps every one of them. Its window is every member with the same crew code, the member included, so a member alone in a crew gets 1.

## Questions that lead there

1. How many members are in HARBOR, and which of them should show that number? (picture: meet)
2. If you group the members by crew code and count, are the sizes right? How many rows come back? (picture: merged)
3. HARBOR is one row after the grouping. Where would its three members' names go? (picture: merged)
4. Suppose no row is merged. For Ravi's row, which rows would you have to count? Is Ravi's own row one of them? (picture: side-by-side)
5. Which rows would you count for Tess, who is alone in HILL? (picture: side-by-side)
6. Why do all the members of one crew get the same number? (picture: side-by-side)
7. How many rows come back now, and what does each one hold? (picture: returned)
8. Now the count is told to go in order of member_id and stop at the current row. What does the first member of HARBOR get? (picture: running)
9. Without a window function, what one question could you ask of every row to count Ravi's crew? (picture: one-at-a-time)
10. If you join each member only to the other members of the crew, what does Tess join to? (picture: partners)
11. Two members of HARBOR are called Lena. What do you get if you count the different names? (picture: names)

## Traps

- **One row for each crew.** The query groups by crew code, so the members are merged away. Ask: "Six members went in. How many rows came out?" Let them run `one-team-everyone`.
- **An order inside the count.** An `ORDER BY` inside `OVER` makes a running count, so a crew of three shows one, two, three. Ask: "Which rows had been counted when the first member got a number?" Let them run `small-depot`.
- **Losing a member who is alone.** The query joins each member to the others in the crew and counts them. Ask: "What does the join give for a member with nobody else in the crew?" Let them run `one-member-team`.
- **Counting names.** The query counts different names, so two people called Ana count as one. Ask: "How many people are in a crew of two members with the same name?" Let them run `same-name-members`.

## Prerequisites

- What `COUNT(*)` counts.
- How `GROUP BY` turns many rows into one row for each group.
- What a window function is, at least in outline.
- For the second approach: a query inside the `SELECT` that uses a value from the outer row.
