## Pattern

Finding rows in one table that have no partner in another, where some values are empty.

## Key insight

A pupil comes back when their group number is filled in and no course group carries that number. An empty number never equals anything, so it has to be handled on purpose on both sides.

## Questions that lead there

1. In the example, which pupils should come back? Name one and give the group number that shows it.
2. Cal has no group number yet. Should he come back, and what in the statement tells you?
3. Ben is in group 3. Is there a course group row numbered 3, and how would you check for one?
4. A draft course group has no number. Could a pupil ever be placed in it, and could its empty number ever equal a pupil's number?
5. Suppose you test each pupil's number against the list of all course group numbers. Run that on a table with a draft group. What do you get, and is it what you expected?
6. For one pupil, how could you tell whether the course groups hold their number? What should happen for a pupil whose number is filled in but found nowhere?
7. Two pupils are called Max. What in the answer tells them apart, and why should each one be judged on their own number?

## Traps

- **Testing against a list.** They compare each pupil's number to every group number in one list. Ask: "What does a comparison with an empty value give, and what does one empty value do to a whole list?" Run `null-group-in-list`.
- **Unplaced pupils returned.** They return every pupil with no matching group, including pupils who have no number. Ask: "Cal's number is empty. Does he have a group that is missing?" Run `unplaced-pupils`.
- **Orphans hidden by a join.** They join pupils to course groups and keep only the matches. Ask: "When a pupil's number has no course group row, what does a join keep for that pupil?" Run `dangling-reference`.
- **Names mistaken for pupils.** They deduplicate or filter on the name. Ask: "Two pupils share a name. Which one has the missing group?" Run `repeated-name`.

## Prerequisites

- Matching rows across two tables on a shared column.
- How a comparison with an empty value comes out.
- Keeping rows by a test on one table's column.
- Reading the rows that a join keeps or drops.
