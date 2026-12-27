## Pattern

A queue of events in time order, where only the latest stretch counts. New events join the back, and old ones leave from the front for good. This is a sliding window over time.

## Key insight

Times never go down, so a call that is too old now is too old for every later call. Allowed calls are stored in time order, so the oldest is always at the front. Move the front past the old ones. The number left decides whether this call runs.

## Questions that lead there

1. Show `question`. For the call at second 20, which earlier dots are inside its window? Does the one at 10 count?
2. Would one count for each block of 10 seconds do? Show `fixed-blocks`, then step through it.
3. At the last step, how many calls ran within 10 seconds? What did the count forget?
4. So where must the window end, and what must we store to count what is in it?
5. If each call reads every stored time, how much work is that for 100,000 allowed calls?
6. When a stored time is too old for this call, could a later call ever need it? Why not?
7. Where in the stored times are the old ones always found?
8. Show `moving-window`, then step through it. When the front is inside the window, why don't we check the times behind it?
9. The call at 17 was rejected. What would go wrong at 20 if we had stored it?
10. One call can move the front past many times. How often can each time be passed in the whole run?

## Traps

- **Counting in fixed blocks.** Calls on the two sides of an edge never see each other. Let them run `fixed-bucket-trap`.
- **Storing rejected calls.** A call that never ran must not use up the limit. Let them run `rejected-not-counted`.
- **Counting a call exactly one window old.** Ask at which second a call at 0 stops counting. Let them run `example-1`.
- **Storing each second only once.** Several calls can share a second, and each allowed one counts. Let them run `zero-time`.

## Prerequisites

- A queue: add at the back, remove from the front.
- Spreading cost over many calls: work done once per item stays small overall.
