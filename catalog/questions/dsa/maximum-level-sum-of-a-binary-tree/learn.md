## Pattern

One pass over the tree, one row at a time, with a running total for each row.

## Key insight

Every node belongs to exactly one level, and a whole level can be finished before the next one starts. So you only need the total of the row you are on and the best total so far.

## Questions that lead there

1. How many times would you visit the nodes near the top if you started from the root for every level?
2. Once you move to the row below, what do you still need from the row you just finished?
3. Which level should you return when two levels have the same sum?
4. What should the best sum start at, if every level's sum could be negative?

## Traps

- **Keeping the last of equal sums.** Ask: "Which level wins a tie?" Let them run `tie-smaller-level`.
- **Starting the best sum at zero.** Ask: "What if every level is negative?" Let them run `negative-climb`.

## Prerequisites

- Trees, and the difference between a node and its children.
- A queue, and a loop that finishes one row before it starts the next.
