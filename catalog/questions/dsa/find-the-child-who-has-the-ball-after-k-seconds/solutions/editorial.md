## Walk the ball one second at a time

The ball turns around at both ends of the line. So we can't just count `k` children forward from child 0.

The simplest way is to act it out. Keep two things: which child has the ball, and a step of `+1` or `-1` for the direction. Each second, add the step. If the ball is now at an end, flip the step.

The picture below walks the fourth example, four children and ten seconds. Each column is one second. Watch what happens at seconds 3 and 6, and how the trail looks after that.

<figure data-figure="walk"></figure>

**Both ends turn the ball.** Flip only at the far end, and the ball runs off the line at child 0. **The line is not a circle either.** With three children, child 2 passes back to child 1, not across to child 0.

### Cost

We do one small step for each second, so this is O(k) time. Two variables are O(1) space. With at most 50 seconds, that is already quick.

## Reduce to one round trip

Look at the trail again. At second 6 child 0 has the ball, about to pass it forward, exactly as at second 0. So the same trip runs over and over. We only need to know how far into a trip second `k` falls.

First, how long is one trip? From child 0 to child `n - 1` there are `n - 1` passes, one fewer than the number of children. Coming back takes `n - 1` more. So a trip takes `2 * (n - 1)` seconds.

A whole trip ends where it began, so leaving it out changes nothing. What is left is the remainder, `place = k % trip`. Dividing and keeping the remainder like this is called modular arithmetic.

Now turn the place into a child. The picture below does it for the first example, where second 7 falls on the way out.

<figure data-figure="way-out"></figure>

On the way out, the ball moves one child away from child 0 each second. So the place is the child.

The next picture uses ten seconds, which falls on the way back. Watch the seconds that are still left in the trip.

<figure data-figure="way-back"></figure>

On the way back, each second brings the ball one child closer to child 0. So the child is the number of seconds left, `trip - place`.

### Why it's correct

The ball is on the way out for the first `n - 1` seconds of a trip, and on the way back for the rest. At place `n - 1` itself both rules agree: it is the far end, `n - 1` seconds in and `n - 1` seconds from the end.

The easy slip is a trip of `2 * n` seconds, as if the far child kept the ball for an extra second. The hidden test `three-children-three-seconds` catches it. The ball goes 0, 1, 2, 1, so the answer is child 1, but the longer trip still has it with child 2.

### Cost

A few sums, whatever the input: O(1) time and O(1) space. At these limits you would not notice the difference. With a billion seconds, the walk takes a billion steps and this still takes a few sums.
