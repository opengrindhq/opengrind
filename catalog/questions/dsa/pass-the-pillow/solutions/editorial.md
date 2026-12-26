## Walk the pillow one second at a time

The pillow doesn't go round in a circle. It turns around at both ends, so we can't just count forward from person 1.

The simplest way is to act it out. Keep two things: who holds the pillow, and which way it is going. Each second, first check for an end. At person `n` the pillow turns back, and at person 1 it goes forward. Then move it one person along.

The picture below walks the third example, three people and six seconds. Watch what happens at seconds 3 and 5, just after the pillow reaches an end.

<figure data-figure="walk"></figure>

**The turn must not come late.** Turn one step after the end, and the pillow goes to a person `n + 1` who doesn't exist.

**Wrapping around is a different walk.** `time % n + 1` sends the pillow from person 3 straight to person 1. They aren't neighbours. The hidden test `turn-back-trap` stops at second 3, where the holder is person 2, not person 1.

### Cost

We do one small step for each second, so this is O(time) time. Two variables are O(1) space. With at most 1,000 seconds, that is already quick.

## Look at one trip only

Look at the walk again. At second 4 the pillow is back with person 1, and seconds 5 and 6 repeat seconds 1 and 2. The walk is one trip there and back, over and over. So we need the length of a trip, and how far into it we are.

The next picture counts one trip for four people. It also shows the easiest slip.

<figure data-figure="trip-length"></figure>

Each way takes `n - 1` hand-offs, so a trip takes `2 * (n - 1)` seconds. The code calls this `cycle`. The hidden test `period-trap` catches a trip of `2 * n`.

Every whole trip ends at person 1, where it began. So leaving out whole trips changes nothing.

<figure data-figure="whole-trips"></figure>

What stays is the remainder, `t = time % cycle`. This step is often called modulo.

Now turn `t` into a person. The last picture does it for every second of a trip. Watch which of the two counts is smaller.

<figure data-figure="smaller-count"></figure>

On the way out, the pillow is `t` hand-offs from person 1. On the way back, it is `cycle - t` hand-offs away. The other count is never smaller, so `min` picks the right one without asking which way the pillow is going. At person `n` the two counts are equal. At the start of a trip `t` is 0, which gives person 1.

The answer is `1 + min(t, cycle - t)`. The 1 is there because people are numbered from 1.

### Cost

A few sums, whatever the input: O(1) time and O(1) space. At these limits you would not notice the difference. With a billion seconds, the walk takes a billion steps and this still takes a few sums.
