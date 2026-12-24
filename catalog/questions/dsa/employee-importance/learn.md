## Pattern

Depth-first search over a tree that is given as a flat list. Index the employees by id, then walk down from one of them and add as you go.

## Key insight

Each employee has at most one manager, so walking down from the given employee reaches everyone below exactly once. A map from id to employee, filled in one pass, turns each search of the list into one lookup.

## Questions that lead there

1. Show `question`. Whose importance counts for employee 9? Who doesn't count, and why?
2. The entry of employee 9 names only 8 and 10. How do we find out about employee 7?
3. While we add one report, what do we need to remember about the other?
4. How would you find an employee in the list with nothing clever? Show `search`, then step through it.
5. Look at the grid. What did we do again at every step? How many reads could that be for 2,000 employees?
6. What could we build in one pass, so that an id leads straight to its employee?
7. Show `walk`, then step through it. Why does employee 8 wait while we go down to 7?
8. Can anyone go on the stack twice? What in the statement rules it out?
9. What would happen to a recursive walk on a line of 2,000 employees?

## Traps

- **Stopping at the direct reports.** Ask what the total owes to people two levels down. Let them run `chain-five`.
- **Using the id as a position.** Ask where employee 1 sits when the list is in another order. Let them run `unsorted-ids`.
- **Treating a negative importance as zero.** Ask what a negative importance does to the total. Let them run `negative-chain`.
- **Forgetting the given employee.** Ask what the total is for someone with no reports. Let them run `single-employee`.

## Prerequisites

- Trees, and visiting every node below a given one.
- Hash maps, for finding a value by its key.
- A stack: the last item put on is the first taken off.
