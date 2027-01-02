## Ask every meeting in every gap

Time here runs up to a billion, so we can't count the active meetings at every moment. We need a few places where counting is enough.

Put every start and end in time order. They cut time into gaps. Inside a gap no meeting starts or ends, so the same meetings are active all the way through. One count answers for the whole gap.

So take the gaps one by one. For each, ask every meeting whether it is active there: `start <= t < end`, where `t` is the moment the gap begins. Keep the gap when the count is exactly `x`. If the last kept window ends where this gap begins, stretch that window instead of adding a new one.

The picture below walks the fourth example, with `x = 2`. Watch the grid: each step fills a whole column with questions.

<figure data-figure="ask-all"></figure>

It is correct, because every gap is counted. But `n` meetings can make about `2n` gaps, and each gap asks all `n` meetings. That is O(n²) time and O(n) space. For 100,000 meetings it is about 20 billion questions. And from one column to the next, few answers change.

## Sweep the boundaries

The count can only change where a meeting starts or ends. So don't count again in each gap. Write down the changes once, and add them up.

Each meeting writes two changes: +1 at its start and −1 at its end. Changes at the same moment are added together. The picture below writes them for the same four meetings. Watch moment 4, where one meeting ends and another starts.

<figure data-figure="changes"></figure>

Now put the moments in time order and walk them with a running count. At each moment, add its change. The result is the count for the gap that follows. Keep the gap or skip it, as before.

The picture below is that walk. Watch the count row: each number is the one before it plus one change.

<figure data-figure="walk"></figure>

This is called a sweep line: a line moves across time and stops only where something changes.

### Why it's correct

After the changes at a moment are added, the count has gained 1 for every meeting that has started. It has lost 1 for every meeting that has ended. What's left is the number active. A meeting's −1 sits at its end, so it is already out of the count there, as the task asks.

Every gap is looked at, so no window is missed. And two kept gaps that touch are joined, so no window is cut in half.

### Joining gaps that touch

It is easy to forget the join. The picture below leaves it out, on three meetings that follow each other with `x = 1`.

<figure data-figure="split"></figure>

A change of 0 is still a moment in our list, so it still cuts a gap in two. The join puts the two halves back together.

### Cost

There are at most `2n` moments. We make one pass to write the changes and one to walk them. Putting the moments in order takes O(n log n) time, which is the total. The changes, the moments and the windows take O(n) space.
