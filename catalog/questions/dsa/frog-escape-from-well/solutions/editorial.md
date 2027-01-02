## Simulate every jump

The frog's gain isn't the same every time. A jump that falls short is followed by a slide, but the last jump isn't.

The simplest way is to follow the frog. Keep its height and a count of jumps. Each pass adds `up`. If that reaches `depth`, return the count. If not, take `down` off and go again.

The picture below runs this on the fourth example, a well 20 deep with jumps of 9 and slides of 6. Watch the order: the check comes after the jump and before the slide.

<figure data-figure="every-jump"></figure>

That order matters. On `lands-on-top`, the fifth jump reaches exactly 90 in a well 90 deep. Code that slides first and checks afterwards makes the frog jump a sixth time.

### Cost

One pass handles one jump. Each pass gains only `up - down`, so the time is O((depth - up) / (up - down)). With a depth of 10^9 and a gain of 1, that is about a billion passes, which is too slow. The space is O(1).

## Count the full cycles directly

Call one jump and its slide a cycle. Every cycle gains the same amount, `step = up - down`. So we can work out where any jump starts without making the ones before it.

The last jump has no slide, so set it apart. It adds the full `up`. That means it gets out from any height of `gap = depth - up` or more, and from nowhere lower.

Now the question is smaller: how many cycles until the frog is at `gap` or above? In the picture below, the shaded band holds every height the last jump can start from. Watch which column reaches it first.

<figure data-figure="last-jump-zone"></figure>

Divide `gap` by `step` and round up. Then add 1 for the last jump. Dividing and rounding up is called ceiling division.

### Why it's correct

After `cycles - 1` cycles the frog is still below `gap`, so that jump falls short. After `cycles` cycles it is at `gap` or above, so the next jump gets out. No earlier jump could.

Rounding down stops one cycle early whenever the division isn't exact. On `just-short-of-top` the gap is 61 and the step is 15. Four cycles reach 60, one short, so the frog needs a fifth.

If `depth <= up`, the first jump is enough. Return 1 before dividing. Otherwise `gap` can be negative and the count comes out too small.

### Cost

The answer takes two subtractions, one division and one addition. That is O(1) time and O(1) space, for any depth.
