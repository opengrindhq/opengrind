## Pattern

A group of recent values that changes by one value at each step, so you update a total instead of rebuilding it.

## Key insight

Each new value enters the group and at most one old value leaves. So the total only needs those two changes, and the average is the total divided by how many values the group holds.

## Questions that lead there

1. How many values does the average depend on, at any call?
2. If you re-add the group each time, how much work is that per call?
3. When a value arrives, which value leaves the group, and when?
4. What happens during the first few calls, before the group is full?
5. What structure keeps the values in arrival order so the oldest is easy to remove?

## Traps

- **Averaging every value seen.** Ask: "Should a value from long ago still count?" Let them run `window-trap`.
- **Dividing by the group size too early.** Ask how many values have arrived on the first call. Let them run `window-larger-than-stream`.
- **Emptying a queue.** Ask what happens when the queue has one value and that value leaves. Let them run `single-window`.

## Prerequisites

- Queues and how they add at one end and remove at the other.
- Keeping a running total up to date.
