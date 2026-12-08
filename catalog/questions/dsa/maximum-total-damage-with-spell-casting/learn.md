## Pattern

Choosing items on a line where picking one rules out the ones close to it, and the best total is built from the best total of what is still allowed.

## Key insight

Group equal items first, since they never block each other. Then, going up the line, the best total is either the best so far, or the current group's total plus the best total from groups far enough below it.

## Questions that lead there

1. If you pick the heaviest group first, what does that rule out, and what is left?
2. Is the heaviest choice always the best one? Can two lighter choices add up to more?
3. Which damages does a spell of damage 3 rule out? Which does a spell of damage 5 rule out?
4. If you have the best total for everything up to some damage, how does that help with the next one?
5. As you move up the line, does the best total up to a damage ever go down?

## Traps

- **Taking the biggest block first.** Ask: "Could one heavy choice be blocking two lighter ones that add up to more?" Let them run `greedy-trap`.
- **Off-by-one on the gap.** Ask: "Which damages does a spell of damage 3 rule out, exactly?" Let them run `two-apart`.

## Prerequisites

- Sorting and grouping with a map or counter.
- Binary search over a sorted list.
- Dynamic programming over a one-dimensional sequence.
