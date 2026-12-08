## Pattern

A sweep with a running count. Mark the changes at the interval edges, then walk the values once.

## Key insight

Coverage changes only at the edges of intervals. Add one where an interval starts, and take one away just after it ends. A running total over the values then says how many intervals cover each value, and a total of zero means a gap.

## Questions that lead there

1. Is the left end covered? By which interval?
2. If you check only the two ends, what could you miss?
3. Where does the number of covering intervals change as you move along the values?
4. How could you keep one running count without checking every interval for every value?

## Traps

- **Checking only the ends.** Ask: "Could there be a gap between two covered ends?" Let them run `gap-in-middle`.
- **Leaving out the end of an interval.** Ask: "Is 4 covered by the interval from 2 to 4?" Let them run `touching-ranges`.

## Prerequisites

- Inclusive ranges.
- A running total over a list.
