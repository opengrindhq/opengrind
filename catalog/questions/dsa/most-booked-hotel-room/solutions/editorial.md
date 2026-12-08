## Tally the bookings

Only the plus events add to the answer, but each one needs a room id to credit. Keep a tally of bookings for each room. Read the events in order. On a plus event, add one to that room's tally. On a minus event, do nothing: the room is free again, and its booking was already counted.

When every event has been read, scan the tallies for the largest value. On a tie, keep the room with the smaller id. Every id has the same length, so comparing two ids as strings gives dictionary order, which is what the problem asks for.

Walkthrough on `["+5C", "+2B", "-5C", "+5C", "-2B", "+0Z"]`:

| Event | Action | Tallies after |
|---|---|---|
| +5C | book | 5C: 1 |
| +2B | book | 5C: 1, 2B: 1 |
| -5C | free, no tally change | same |
| +5C | book | 5C: 2, 2B: 1 |
| -2B | free, no tally change | same |
| +0Z | book | 5C: 2, 2B: 1, 0Z: 1 |

The largest tally is 2, for room 5C, so that is the answer.

Complexity: one pass over the n events, so O(n) time. There are only 260 possible rooms, so the tallies take O(1) space.
