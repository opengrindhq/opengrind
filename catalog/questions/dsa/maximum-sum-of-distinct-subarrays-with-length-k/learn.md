## Pattern

A window of fixed length that moves one step at a time. Update what you know about the window from the value that enters and the value that leaves, instead of rereading the whole window.

## Key insight

Moving the window changes only two values: one enters at the front and one leaves at the back. So the sum changes by two numbers, and a count of each value tells you in constant time whether the window still has k different values. Nothing needs to be recomputed.

## Questions that lead there

1. How many values does each run have to read if you check every run from scratch?
2. When the window moves one step, which values change?
3. How can you tell that a window holds no repeats, without looking at all of its values again?
4. Once a value has left the window, what should happen to the record of it?
5. What is the answer when no run counts, and what does that do to your starting value?

## Traps

- **Ignoring repeats.** The biggest sum can come from a run that repeats a value. Let them run `duplicate-biggest`.
- **Remembering values that have left.** A value that has gone out of the window must stop blocking runs. Let them run `never-forget`.
- **Forgetting a copy is still inside.** When a value leaves, another copy of it may still be in the window, so it can't just be dropped from a set. Let them run `copy-stays`.
- **Allowing shorter runs.** Only runs of exactly k values count, even when a shorter run has a bigger sum. Let them run `no-valid-window`.

## Prerequisites

- Arrays and running totals.
- Counting with a dictionary or a map, and removing an entry when its count reaches zero.
