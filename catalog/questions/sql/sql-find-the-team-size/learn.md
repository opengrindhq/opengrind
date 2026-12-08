## Pattern

Attaching a group total to every row of a table, without collapsing the rows.

## Key insight

Each member needs the size of their own crew. Count the members who share a crew code, then attach that count to each member row. Grouping alone merges the members into one row per crew, so the individual members disappear.

## Questions that lead there

1. Take the example. How many members are in NORTH, and does Mira count herself?
2. If you group the members by crew code, how many rows come back for NORTH? Can you still see every member's id?
3. What should the output look like for Mira: one row, or one row for each member of her crew?
4. Suppose a crew has only one member. What does a join between members and the other members of their crew return for that member?
5. Could you count the crew from inside each member's own row? What would the inner condition compare?
6. Is there a way to keep every member row and still add a count that covers all the rows of that crew?
7. What must stay true about the number of rows in the output, once each row carries its count?

## Traps

- **Collapsing into one row per crew.** They group by crew code and lose each member. Ask: 'After the grouping, can you still tell Ivo from Jay?' Run `one-team-everyone`.
- **Losing lone members.** They pair each member with the others in the crew and drop anyone with no partner. Ask: 'What does the join give for a member whose crew has nobody else?' Run `one-member-team`.
- **Counting names, not crews.** They count distinct names in a crew, so two people called Ana look like one. Ask: 'What is the crew size when two members share a name?' Run `same-name-members`.
- **Matching codes loosely.** They compare crew codes with a prefix pattern, so N1 and N10 get mixed up. Ask: 'Are N1 and N10 the same crew?' Run `similar-crew-codes`, which shows N1 at 2 and N10 at 3.

## Prerequisites

- What COUNT returns, with and without a column.
- How GROUP BY turns many rows into one row per group.
- Joining a table to itself on a shared column.
- Using a count inside the select list.
