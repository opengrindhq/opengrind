## Pattern

Grouping with hash sets: one pass puts each session in the set of the step it reached, then a second pass compares the sizes of neighbouring sets.

## Key insight

A set keeps each session once, so its size is the number of different sessions at that step. Repeats and the order of the events stop mattering.

## Questions that lead there

1. Show `question`. How many sessions reached step 0, and how many reached step 1?
2. What is the rate from step 0 to step 1, per thousand and rounded down?
3. A session logs the same step twice. How many times should it count there?
4. You are reading one event. With no cleverness at all, how would you find out if it is a repeat? Show `check-earlier`, then step through it.
5. How many comparisons is that for 100,000 events with no repeats?
6. Looking back answers one question about a session and a step. What could you keep so the answer is ready?
7. Session 41 is at step 0 and then at step 1. Should it count at both? So is one collection enough?
8. Show `gather`, then step through it. What happens to the row when session 41 repeats step 0?
9. The log is read. Where do you see the count for each step?
10. How do you turn two neighbouring counts into a rate? Show `compare`, then step through it.
11. What should happen when nobody reached the earlier step?
12. What goes wrong if you add one for every event? Show `every-event`, then step through it.

## Traps

- **Counting events instead of sessions.** Ask: "If one session logs a step three times, how many sessions is that?" Let them run `repeat-events-trap`.
- **Comparing only with the event just before.** The log is in no order, so a repeat can come much later. Let them run `example-4`.
- **One set for the whole flow.** Ask: "Can the same session count at two steps?" Let them run `full-funnel`.
- **Dividing when the earlier step is empty.** Ask what the rate should be if nobody was there. Let them run `example-3`.
- **Dividing by step 0 every time.** Ask which two steps each rate compares. Let them run `example-1`.
- **Holding rates at 1000.** Ask if a later step can have more sessions than the one before it. Let them run `unsorted-steps`.

## Prerequisites

- Looping over two lists side by side.
- Adding to a set, and knowing that it ignores repeats.
- Integer division that rounds down.
