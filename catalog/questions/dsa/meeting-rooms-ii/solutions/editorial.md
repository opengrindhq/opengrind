## Scan the rooms

Two meetings can share a room only if one has ended before the other starts. With many meetings, it is hard to see who should share with whom.

So do what a person at a front desk would do. Take the meetings in start order. For each one, look down the rooms for one that is free by its start. If there is one, use it. If not, open a new room.

All we keep for a room is the time it is next free. A room is free for a meeting when that time is at or before the meeting's start.

The picture below runs this on the fourth example, `[[4, 8], [0, 5], [1, 3], [3, 6], [7, 9]]`. Each row of the timetable is a room. Watch what is true each time a new room is opened.

<figure data-figure="rooms"></figure>

A new room is opened only when every open room is in use. At that moment the new meeting runs beside all the others, so each needs a room of its own. No plan could use fewer.

But each meeting may look at every room. That costs O(n × r) time, where `r` is the number of rooms, and O(r) space. If thousands of long meetings overlap, `r` is close to `n`, and the work grows like n².

## Sorted sweep

The timetable also showed what the answer is: the largest number of meetings running at the same moment. To find that number, we don't need to know which room a meeting is in. We only need to count.

A start puts one more room in use. An end gives one back, and it makes no difference whose meeting ended. So the starts and the ends can be pulled apart. The picture below shows the same meetings, then only their starts and ends.

<figure data-figure="starts-and-ends"></figure>

At any moment, the rooms in use are the starts so far less the ends so far. So sort the starts and the ends separately, and walk the two lists together. Always take the earlier of the next start and the next end. Count up for a start, down for an end, and remember the highest count. Walking along a line of events like this is called a sweep.

The picture below runs it on the same meetings. Pointer `i` is on the next start and `j` on the next end. Dots already taken turn into squares. The shaded hour is where we are on the clock.

<figure data-figure="sweep"></figure>

The sweep stops after the last start. The ends still waiting can only lower the count, so they are never looked at.

### When a start and an end fall together

A meeting runs up to its end, but not including it. So at a shared time the old meeting has already left, and its room is free. The end must be taken first. In the code, that is why a start is taken only when `start < end`, and not when they are equal.

The picture below gets this wrong on `[[0, 5], [5, 10], [2, 6]]`. Watch the count at 5.

<figure data-figure="tie"></figure>

It returns 3, but two rooms are enough: the meeting from 5 to 10 takes the room that was freed at 5.

### Cost

Sorting the two lists takes O(n log n) time. The walk takes each start and each end at most once, so it adds only O(n). The two sorted lists take O(n) space.

Another common answer keeps the first approach, but holds the rooms' end times in a min-heap, which always has the earliest one on top. If that room isn't free, no room is. This is also O(n log n), and it helps when you must say which room each meeting gets.
