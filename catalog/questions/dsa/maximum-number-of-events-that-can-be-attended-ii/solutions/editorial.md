## Check every earlier event

Sort the events by end day. Build one row of totals for each count from 1 to `k`. For event `i`, its best total is the largest of three things: the best total so far, the event's value alone, or its value added to the best total of any earlier event that ends before it starts. Every earlier event in the list is checked for that, so each row costs O(n²).

This is correct, but with `n × k` up to a million the work is far too much when `n` is large. The time is O(k × n²) and the space is O(n).

## Sort by end day and fill one row per count

Sort by end day. The events that can come before an event are the ones that end before it starts. In the sorted list those are always the first few events, so a binary search gives how many there are. Call that number `before[i]`.

Now each row is one pass. For event `i`, take the larger of the best total so far and the event's value plus the best row entry for its first `before[i]` events, where that row uses one fewer event.

Take the events `[2, 3, 3]`, `[1, 4, 5]`, `[5, 6, 4]` and `[7, 7, 9]`, already sorted by end day, with `k = 2`. For the last event, the events that end before day 7 are the first three. With one event allowed, the best of those three is 5. So the best total is `9 + 5 = 14`.

The time is O(n log n + n × k), and the space is O(n), because only the previous row is kept.
