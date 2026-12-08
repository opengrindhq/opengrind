## Pattern

Follow a chain of jumps from each start, and remember where earlier walks went so no index is walked twice.

## Key insight

An index that an earlier walk already passed leads to a dead end, so a later walk can stop there. That means each index is only visited once across all the walks.

## Questions that lead there

1. Pick one index and follow its jumps. How do you know the walk has gone round a loop?
2. What makes a loop count? Check it against the direction rule and the one-index rule.
3. If you start from every index, how many steps might that take for 5,000 values?
4. Suppose a walk reaches an index that an earlier walk already visited. What do you know about where that earlier walk went?
5. So what should the later walk do when it gets there?

## Traps

- **Checking the direction only at the start.** Ask: "What if the walk changes direction halfway?" Let them run `mixed-sign-trap`.
- **Counting a jump onto the same index.** Ask whether a loop of one index is a loop by the statement's rules. Let them run `self-loop-only`.
- **Treating an index an earlier walk reached as a loop.** Ask whether reaching an old index means this walk came back to itself. Let them run `rising-steps`.

## Prerequisites

- Arrays and modular arithmetic for wrapping round.
- Following a chain of links until it repeats.
