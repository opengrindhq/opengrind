## Pattern

Search over the answer. Pick a candidate, check it in one pass, and use faster-is-never-worse to throw away half the candidates.

## Key insight

A faster speed never arrives later. So the speeds that work are every speed from the answer up. You do not need to find the answer directly: you only need a check that says yes or no for one speed.

## Questions that lead there

1. Suppose you try one speed. How long does each ride take, and when does each train leave?
2. Which rides end on a whole hour, and which ride is different? Why?
3. If one speed arrives in time, what happens to the arrival at a faster speed?
4. So the speeds that work form what kind of range?
5. How many speeds are there between 1 and 10^7, and how many checks does halving need?
6. Can you avoid decimals when you compare the arrival with the hour?

## Traps

- **Waiting after the last ride.** Ask: "Is there a train to catch after the last ride?" Let them run `waits-after-last-trap`.
- **Ignoring the waits.** Ask: "If a ride ends at 1.5 hours, when does the next train leave?" Let them run `no-wait-trap`.
- **Trying speeds one by one.** Ask: "How many checks is that for a speed near 100,000?" Let them run `max-size-equal-long`.

## Prerequisites

- Binary search over a range of integers.
- Ceiling division on integers.
- Comparing values with a fixed number of decimal places without floating point.
