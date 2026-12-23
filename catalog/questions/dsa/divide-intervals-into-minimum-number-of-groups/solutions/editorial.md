## Sequential greedy group assignment

Two intervals can share a group only if one ends before the other starts. With many intervals, it is hard to see who should share with whom.

So decide one interval at a time, in start order. For each one, look down the groups for one that is free. If there is one, join it. If not, open a new group.

All we keep for a group is the end of its latest interval. A group is free when that end is before the new start. Equal is not enough, because both intervals would contain that number.

The picture below runs this on the fourth example, `[[6, 9], [1, 6], [2, 3], [8, 10], [5, 7]]`. Each row of the grid is a group. Watch what is true each time a new group is opened.

<figure data-figure="groups"></figure>

A new group is opened only when every open group covers the new start. At that moment all those intervals contain one same number, so each needs a group of its own. No plan could use fewer.

But each interval may look at every group. With `k` groups that is O(n × k) time, after an O(n log n) sort, and O(n) space. If 100,000 intervals all overlap, that is about 5 billion looks, which is too slow.

## Two pointers over sorted starts and ends

The grid also showed what the answer is: the largest number of intervals that contain one same number. To find it, we don't need to know which group an interval is in. We only need to count.

A start opens one more interval. An end closes one, and it makes no difference whose end it is. So the starts and the ends can be pulled apart. The picture below shows the same intervals, then only their starts and ends.

<figure data-figure="starts-and-ends"></figure>

The intervals that contain a number are the starts up to it, less the ends before it. That count can only grow at a start, so the starts are the only numbers worth checking.

So sort the starts and the ends separately, and walk the two lists together. Always take the smaller of the next start and the next end. Count up for a start, down for an end, and remember the highest count. Walking along a line of events like this is called a sweep line.

The picture below runs it on the same intervals. Pointers `s` and `e` are on the start and the end compared at that step.

<figure data-figure="sweep"></figure>

The walk stops after the last start. The ends still waiting can only lower the count, so they are never looked at.

### When a start and an end fall on the same number

An interval contains its own end. So at a shared number the old interval is still there when the new one starts, and the two must be counted together. The start goes first. In the code, that is why the test is `start <= end`, and not `start < end`.

The picture below gets this wrong on `[[1, 3], [3, 5]]`. Watch the count at 3.

<figure data-figure="touch"></figure>

It returns 1, but both intervals contain 3, so they need 2 groups.

### Cost

Sorting the two lists takes O(n log n) time. The walk takes each start and each end at most once, so it adds only O(n). The two sorted lists take O(n) space.

Another common answer keeps the first approach, but holds the groups' latest ends in a min-heap, which always has the smallest one on top. If that group isn't free, no group is. This is also O(n log n), and it helps when you must say which group each interval gets.
