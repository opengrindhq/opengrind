## Pattern

Keeping the rows that have no matching row in another table, where a missing value must not hide the answer.

## Key insight

Ask the question for each baker on its own: did this baker make a run to Riverside Cafe? A baker with no such run must stay in the answer. A run with no baker recorded belongs to nobody, so it cannot remove anyone.

## Questions that lead there

1. Read the example. Which bakers made a run to Riverside Cafe, and which did not?
2. Dev has no runs at all. Does Dev belong in the answer, and why?
3. Ben made a run to Mill Street Deli. Is that a reason to leave him out?
4. Ada made two runs to Riverside Cafe. How many times should she appear in the answer, and why?
5. If a run has no baker recorded, which baker does it count against?
6. Suppose you first list the baker ids of all the Riverside runs. What happens to a baker whose id is not on that list?
7. What small change to your query would keep a baker who has no runs at all?

## Traps

- **Keeping bakers who sold to the cafe and others.** They filter the runs to other cafes. Ask: does Ada still have a Riverside run when she also has a Mill Street run? Run `sold-and-others`.
- **Losing bakers with no runs.** A join drops them. Ask: where do Ada and Ben appear if neither has any runs at all? Run `never-sold`.
- **Letting a missing baker id decide the answer.** Ask: a run with no baker recorded, whose name should it remove? Run `null-assignment`.
- **Trusting names.** Ask: are two bakers with the same name the same baker? Run `same-name`.

## Prerequisites

- Joining two tables on a shared id.
- Filtering with WHERE and a text comparison.
- What a missing value means in a column.
- Reading a result by hand against a small table.
