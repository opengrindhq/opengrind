## Pattern

Walk a tree of reports from one node, adding what you find. The list you are given is a tree stored as a flat list.

## Key insight

Each employee has one leader, so the reports form a tree and each employee is reached exactly once when you walk down from the given one. Looking employees up by id first keeps each step quick, and a stack of ids keeps the walk going however deep the chain of reports is.

## Questions that lead there

1. Whose importance counts? Start at the given employee. Who is next?
2. How many times would you look up one employee if you scanned the list each time?
3. What do you need to keep track of while you walk, and in what order?
4. Can any employee be reached twice? Why not?
5. What happens to the call stack on a line of two thousand managers?

## Traps

- **Only direct reports.** Ask what the total owes to people two levels down. Let them run `chain-five`.
- **Trusting the list order.** Ask where employee 1 sits when the list is unsorted. Let them run `unsorted-ids`.
- **Clamping negative importance.** Ask what a negative score does to the total. Let them run `negative-chain`.

## Prerequisites

- Trees and walking them: visiting every node reachable from a start node.
- Hash maps for fast lookup by key.
