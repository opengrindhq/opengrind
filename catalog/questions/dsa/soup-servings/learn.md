## Pattern

A chance over a process with two counters that go down in steps. Each state averages over a few next states, and the answer is the chance at the start.

## Key insight

Count in units, not in ml, so there are fewer states. And once both soups hold a lot, A is almost sure to run out first (a turn serves more of A than of B on average), so the answer for large volumes is close enough to 1 to stop there.

## Questions that lead there

1. If each soup holds one unit, what is the chance that A empties first after one turn?
2. What is the chance from a state with A empty and B not?
3. When both soups empty in the same turn, what counts for A?
4. How many states can come up if the volume is 3 units each?
5. How does the answer change as the volume grows? Does it climb toward 1, or away from it?
6. At what volume is the answer close enough to 1 that the table is not needed?

## Traps

- **Rounding the volume down.** Ask: "What happens to 1 ml when a serving takes 25 ml?" Let them run `one-ml`.
- **Stopping too early.** Ask: "How close to 1 is the answer at 4,000 ml, and how close does it need to be?" Let them run `cut-off-trap`.

## Prerequisites

- Expected values over a random choice with equal chances.
- Memoization of a recursion over two counters.
- Reasoning about how a tolerance limits how much precision is needed.
