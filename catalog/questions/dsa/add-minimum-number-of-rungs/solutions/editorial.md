## Fill one gap at a time

The ladder can be very tall, and any height without a rung is a place for a new one. That looks like a huge number of choices.

Start with a plain way that works. Stand on the ground and look at the next rung. If it is out of reach, put a new rung as high as one climb goes, `dist` above you, and climb to it. Repeat until you stand on the highest rung.

This gives the right count, but it places new rungs one by one. With a single rung at height 1,000,000,000 and `dist = 1`, it places 999,999,999 of them. The time grows with the answer, not with the list.

### One gap

You must stop on every rung you are given, since a climb only goes to the next rung above. So the ladder splits into gaps, from where you stand up to the next rung. A new rung helps only the gap it is in. We can count the new rungs for one gap, then add the counts.

The picture below grows a gap one height at a time, with `dist = 2`. Watch where the last climb ends.

<figure data-figure="four-gaps"></figure>

Every climb but the last ends on a new rung. The last one ends on the rung that is already there. So leave out the top height of the gap, and count the full climbs in what remains: `(gap - 1) // dist`. The `//` divides and drops the remainder.

One division replaces all the placing inside a gap, however tall it is.

### Walking up

Keep `height`, where you stand, starting at 0. The picture below walks `rungs = [3, 9, 10]` with `dist = 2`.

<figure data-figure="walk"></figure>

### Why it is correct

This is a greedy method: go as far as you can before adding anything.

**The count is enough.** Put the new rungs `dist` apart. What is left at the top is never more than `dist`, so the last climb reaches the next rung.

**One fewer is not.** Say the count is `c`. With `c - 1` new rungs, a gap has `c` climbs, which cover at most `c * dist`. That is no more than `gap - 1`, so they stop short.

The new rungs always sit at integer heights with no rung yet, since they are strictly inside a gap.

### Traps

**A new rung for every full climb.** `gap // dist` looks natural. It is one too many when the gap divides evenly by `dist`. The picture below runs it on the same ladder, where it returns 4 instead of 3.

<figure data-figure="every-climb"></figure>

**One new rung for every tall gap.** A gap may need several. On the same ladder, the gap from 3 to 9 needs two.

**Forgetting the ground.** The first gap starts at height 0, not at the first rung. With one rung at height 4 and `dist = 2`, starting at the first rung returns 0. The answer is 1.

### Cost

Each given rung takes one subtraction and at most one division, so the time is O(n), where `n` is the number of rungs. We keep only the height and the count, so the extra space is O(1). The answer is below 1,000,000,000, so it fits in a 32-bit integer.
