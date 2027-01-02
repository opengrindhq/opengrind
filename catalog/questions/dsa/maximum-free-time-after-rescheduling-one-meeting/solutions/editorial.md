## Try every other gap

A meeting could move to a great many start times. Trying each one would take forever, so look at the free time and not at the meetings.

With `n` meetings there are `n + 1` gaps: one before the first meeting, one between each pair of neighbours, and one after the last. A gap can be 0 long, where two meetings touch.

Moving one meeting can do two things:

- **It slides.** Push the meeting to one side of its own space. The two gaps beside it join into one.
- **It leaves.** Put the meeting in another gap. The two gaps join, and the time the meeting took becomes free as well.

Leaving always opens more, but the meeting needs a gap at least as long as itself. That gap can't be one of the two beside it. Moving there is only a slide.

So take each meeting in turn and look for the longest gap that doesn't touch it. The picture below does this on the fourth example. Watch B: it is the only meeting that can't leave.

<figure data-figure="move-each"></figure>

Nothing better can be missed. A gap grows only when a meeting at its edge moves, and we try every meeting. Leaving all of them in place never wins: sliding a meeting opens at least as much as either gap beside it.

For each of `n` meetings we read all the gaps. That is O(n²) time, about 10 billion looks for 100,000 meetings, which is too slow. The list of gaps takes O(n) space.

## Sort the gaps by length

We read all the gaps to find one number: the longest gap that doesn't touch the meeting. If the meeting doesn't fit there, it fits nowhere else.

So sort the gaps once, longest first. For each meeting, take the first gap in that order that doesn't touch it. Only two gaps touch a meeting, so the one we want is always among the first three.

<figure data-figure="by-length"></figure>

The code also compares the answer with other gaps left after the move. They never win: every gap is beside some meeting, so sliding that meeting already opens at least as much.

Sorting takes O(n log n) time, and each meeting then takes constant work. The sorted order takes O(n) space.

## Keep the longest gap on each side

Sorting does more than we need. The gaps that don't touch a meeting form two runs, one on its left and one on its right. Step to the next meeting, and each run changes by only one gap. So its longest gap can be carried along.

Start with the right side. The picture below goes from the last meeting back to the first. Each step lets in one gap and keeps the longer of two numbers.

<figure data-figure="from-the-right"></figure>

These numbers are suffix maximums: the largest value from a position to the end. The left side needs only one number, carried along as we walk from left to right.

Now each meeting needs one comparison: its length against the longer of the two sides. The picture below walks the same event.

<figure data-figure="both-sides"></figure>

### Why it is correct

Every meeting is tried. For each one, the two sides together hold every gap it could leave to. Its length is added only when one of those is long enough.

Three mistakes are common:

- **Counting a gap beside the meeting.** In `longest-gap-touches-it`, the only gap that could hold the first meeting is right after it. The answer is 5, but this mistake gives 8.
- **Skipping a meeting that can't leave.** It can still slide. In `too-long-to-jump` neither meeting can leave, and the answer is 4, not 2.
- **Assuming a meeting always fits.** In `long-first-meeting-stuck` the answer is 1, not 6.

### Cost

One pass builds the gaps, one fills the right side and one walks the meetings. That is O(n) time. The gaps and the numbers for the right side take O(n) space.
