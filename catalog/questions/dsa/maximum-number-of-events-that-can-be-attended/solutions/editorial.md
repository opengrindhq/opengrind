## Day by day, take the soonest end

Walk through the days in order. On each day, attend the open event that ends soonest. To find it, scan every event on every day. That takes O(D · n) time for n events and a last day D, and O(n) space. It is correct, but at 100,000 events and days it is far too slow.

## Sort by end, take the first free day

Handle the events in order of their last day. An event that ends sooner has fewer days to choose from, so it goes first. Give it the earliest day, not before its start, that no earlier event has taken. If that day is still inside its range, attend the event on it. Giving the event the earliest free day leaves the most room for the events after it.

To find the earliest free day quickly, keep a map. Each taken day points to the next day to try. Follow the pointers to the first day not taken, and shorten the chain as you go, so repeated lookups stay close to constant time.

Walk through `[[1, 3], [2, 2], [2, 2]]`. Sorted by end, it becomes `[2, 2], [2, 2], [1, 3]`.

| Event | First free day from its start | Inside its range? | Attended on | Count |
|---|---|---|---|---|
| [2, 2] | 2 | yes | day 2 | 1 |
| [2, 2] | 3 | no | none | 1 |
| [1, 3] | 1 | yes | day 1 | 2 |

The answer is 2. Sorting takes O(n log n) time, and the map lookups are close to constant time, so the total is O(n log n). The map uses O(n) space.
