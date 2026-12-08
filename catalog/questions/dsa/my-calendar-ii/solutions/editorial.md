## Sweep every booking on each call

Keep every accepted event. For a new event, list the start and end moments of all the events, the new one included, and sort them. Walk through the list, counting how many events are open at each moment. If that count reaches three, refuse the event. At the same moment an end comes before a start, because the events are half-open and an event that starts where another ends doesn't share a moment with it.

Each call costs O(n log n) for the sort, where `n` is the number of bookings so far. The statement allows at most 1000 calls, so this is fast enough. Say so out loud: with that limit, a simple method is a sound answer.

## Keep the bookings and the double-covered stretches

Keep two lists: every accepted booking, and the stretches already covered twice.

A triple booking can only happen inside a double-covered stretch. So a new event is refused if it overlaps any stretch in the second list. If it's accepted, every place where it overlaps an earlier booking becomes a new double-covered stretch. Each call costs O(n), with O(n) space.

On the first example, the bookings are accepted in this order:

| Event | Overlaps | Double-covered stretches after | Result |
|---|---|---|---|
| [1, 4) | none | none | true |
| [2, 6) | [1, 4) on 2 to 4 | 2 to 4 | true |
| [5, 8) | [2, 6) on 5 to 6 | 2 to 4, 5 to 6 | true |
| [3, 5) | overlaps 3 to 4, a double stretch | unchanged | false |

The last event overlaps the stretch 3 to 4 that two earlier events already share, so it is refused.
