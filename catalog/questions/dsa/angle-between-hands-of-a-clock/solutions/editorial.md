## Count ticks between the hands

The minute hand is easy to place. The hour hand is not: it only points straight at a number when `minutes` is 0.

The simplest way to place both is to wind the clock from 12:00, one minute at a time. That is up to 719 moves for 11:59. But both hands turn at a steady speed, so one multiplication does all the moves at once. No solution here needs a loop.

A clock face already has a scale printed on it: 60 ticks, one for each minute. So count in ticks first. The minute hand is on tick `minutes`. The hour hand crosses 5 ticks in an hour, so it moves one tick every 12 minutes.

The picture below does this for 6:30. Watch the orange hour hand leave the 6.

<figure data-figure="ticks"></figure>

The **gap in ticks** is one hand's tick minus the other's, without its sign. Multiply it by 6 to get the **gap in degrees**. Then return the smaller of the gap in degrees and 360 minus that gap.

### The trap: whole-number division

At 6:30 the hour hand has moved 2.5 ticks. In C++ and Java, `minutes / 12` on two integers gives 2, and the answer comes out as 12 instead of 15. Divide by `12.0`.

### Cost

A few sums, whatever the time: O(1) time and O(1) space.

## Measure both hands in degrees

Why go through ticks at all? **Each hand turns a fixed number of degrees every minute, so its angle from the 12 is one short sum.** The minute hand turns 6 degrees a minute. The hour hand turns 30 degrees an hour, which is half a degree a minute.

The picture below measures both hands at 4:50, the third example. Watch the hour hand move on from 120 to 145 degrees.

<figure data-figure="angles"></figure>

Leaving out that last move gives 180 here instead of 155. At 6:30 it gives 0 instead of 15.

### The other way round

The gap is only one of the two angles. At 1:50 it is the larger one, as the picture below shows.

<figure data-figure="other-way"></figure>

So the last line returns the smaller of `gap` and `360 - gap`.

### Why it's correct

Both angles start at the 12 and grow clockwise, so their difference is one way round from hand to hand. It is between 0 and 360. The rest of the circle is the other way round. The hands make no third angle, so the smaller of these two is the answer. They add up to 360, so the smaller is never above 180.

### The edges

The picture below runs the same sums on four times that catch mistakes.

<figure data-figure="edges"></figure>

`hour % 12` turns 12 into 0, so the hour hand starts at 0 degrees and not 360. The final answer would survive without it. A hand at 360 only swaps the two ways round, and we take the smaller one anyway. Keep it, so that every angle in the code is the one on the face.

### Cost

This is O(1) time and O(1) space too, so it is no faster than counting ticks. What it saves is a unit: there is no change from ticks to degrees at the end, and no division.
