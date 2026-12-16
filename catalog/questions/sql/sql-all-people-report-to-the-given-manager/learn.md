## Pattern

Finding everything below one node in a tree stored as a single table, where each row names its parent. The number of levels is unknown, so one step is repeated until it finds nothing new.

## Key insight

Each member has one manager, so the answer grows downwards from the head, one round at a time. The first round is the members who report to staff 1, leaving staff 1 out. Each later round is whoever reports to someone in the round before. When a round finds nobody, the walk is done.

## Questions that lead there

1. Look at the table. Who reports to staff 1, and which row on that list is not really under the head? (picture: direct)
2. Join the table to itself once. Who do you reach, and who is missing? How many joins would reach Ken? (picture: fixed-joins)
3. How could one step be repeated until a round finds nobody? What do the first round and the next rounds each look at? (picture: rounds)
4. Suppose the first round kept staff 1. What does the second round find? Does it ever stop? (picture: going-round)
5. The walk finds ids in the order of its rounds. What is left to do before the rows match the statement? (picture: outcome)
6. Pia, staff 8, has a manager on record. Does that put them under the head? Where does Pia's chain of managers end? (picture: stranger)
7. Omar, staff 7, has no manager on record. Can the walk down ever reach Omar? (picture: stranger)

## Traps

- **Joining the table to itself a fixed number of times.** It passes the example. Ask: "How many levels can a clinic have, and can you know that in advance?" Let them run `four-levels-deep`, or `three-levels-and-a-stranger`, where Ken is missed.
- **Starting the walk from staff 1.** The head points at themself, so the head lands in the answer, and a walk that keeps every row can go round forever. Ask: "What does your first round do with the row for staff 1?" Let them run `head-only`, or `three-levels-and-a-stranger`.
- **Keeping any member who has a manager on record.** Having a manager does not mean the chain ends at the head. Ask: "Where does the chain of managers for staff 32 end?" Let them run `separate-branch`, or `three-levels-and-a-stranger`, where Pia comes back.
- **Walking up from each member and keeping every walk.** A walk can stop at an id that is not in the table. Ask: "Where does the walk from staff 5 end?" Let them run `dangling-reference`.

## Prerequisites

- Joins between a table and itself.
- Filtering on a column that can be NULL, and on an id that may not exist.
- Repeating a step until nothing new turns up.
