## Pattern

Finding everything below one node in a tree stored as a single table, where each row points at its parent.

## Key insight

Each member has one manager, so the answer can grow downwards from the head. Start with the members who report to staff 1, leaving staff 1 out. Then keep adding anyone who reports to someone already on the list, until nobody new appears.

## Questions that lead there

1. Look at the example. Who is in the answer, and who reports to whom? Where does staff 6 sit?
2. Suppose a chain of managers ran five levels under staff 1. How many joins would your query need to reach the bottom?
3. A member's reports_to holds an id that is not a row in the table. Does that member belong in the answer?
4. Some members have no manager on record. Can such a member ever reach staff 1?
5. Staff 1 reports to staff 1. If you follow reports_to round from staff 1, where do you end up?
6. Leave staff 1 aside. Who reports to staff 1? Who reports to them? How would you know you are done?
7. The question wants the rows in one order. Does your result come back that way?

## Traps

- **Joining the table to itself a fixed number of times.** It passes the example. Ask: "How many levels can a clinic have, and can you know that in advance?" Let them run `four-levels-deep`.
- **Starting the search from staff 1.** The head points at themself, so the head lands in the answer, and the search can go round forever. Ask: "What does your search do with the row for staff 1?" Let them run `head-only`.
- **Keeping any member who has a manager on record.** Having a manager does not mean the chain ends at the head. Ask: "Where does the chain of managers for staff 32 end?" Let them run `separate-branch`.
- **Walking up from each member and keeping every walk.** A walk can stop at an id that is not in the table. Ask: "Where does the walk from staff 5 end?" Let them run `dangling-reference`.

## Prerequisites

- Joins between a table and itself.
- Filtering on a column that can be NULL, and on an id that may not exist.
- Repeating a step until nothing new turns up.
