## Pattern

A greedy walk from left to right. Each entry decides one flip, and no decision is ever taken back.

## Key insight

When we reach an entry, every flip that starts earlier is decided, and every flip that starts later misses it. Only the flip starting there is still open. So a 0 forces that flip and a 1 forbids it.

## Questions that lead there

1. Show `question`. Which operations can change the first entry?
2. If the first entry is 0, do we have a choice? If it is 1, do we?
3. Two flips cover the same entry. What does it read? What about three?
4. Show `bars`, then step through it. Before each step, count the bars over the entry and say what it reads.
5. In `bars`, which of the earlier flips can still reach the entry we are on? How much work is asking them all?
6. Show `one-open` and add its groups one at a time. For each entry, which bar is still open?
7. What happens at the last two entries? Can a flip start there?
8. How could we read an entry without counting flips at all? Show `settle`, then step through it.
9. Could another set of flips, or a smaller one, also work?
10. Show `stuck`, then step through it. Why is there no way out at the end?

## Traps

- **Flipping a shorter piece at the end.** Ask: "Are there three entries left to flip?" Let them run `tail-trap`.
- **Reading the original values after a flip.** Ask: "Which entries did your last flip change?" Let them run `overlap-trap`.
- **Skipping the check at the end.** Ask what the last two entries read when the walk stops. Let them run `four-zeros`.
- **Counting zeros.** Ask whether each 0 costs one operation, once flips turn a 1 into a 0. Let them run `zeros-spaced`.

## Prerequisites

- Arrays and a single pass over them.
- Flipping a bit, with XOR or with 1 minus the value. Flipping twice changes nothing.
