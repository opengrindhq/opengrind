## Lower the object one unit at a time

The object falls and slides, and each slide moves it to a new x. So we can't tell at the start which props it will meet.

The simplest way is to copy the fall. Start just above every prop, and go down one unit at a time. At each unit, check every prop: does the object meet one here? If it does, slide to that prop's lower end and carry on from there.

The picture below runs this on the second example. The props are named A, B and C, in list order. Watch the shaded strip, which is the unit being checked.

<figure data-figure="unit-drops"></figure>

Two details matter. A landing can be between two whole heights, so a step looks at the whole unit, not only at its floor. And two props can be met inside one unit, so the code takes the higher one.

This is correct, but most steps find nothing. With `n` props and a highest end at height `H`, there can be `H` steps, and each checks all `n` props. That is O(n · H) time and O(1) space: about 10 million checks at the limits.

## Repeatedly drop onto the highest prop below

Between two props, nothing happens to the object. Its x stays the same until something stops it. So skip the empty units and jump straight to the next landing.

Which prop is that? The object falls from above, so it meets the highest prop under it first. Slide to that prop's lower end, and ask the same question from there. Stop when no prop is below.

The picture below does the same fall in three steps, one for each search.

<figure data-figure="landings"></figure>

### Find the highest prop below

One pass over the props finds it. A prop counts only if it covers the object's x, ends included, and is below the object there. Among those, keep the highest.

A prop is slanted, so its height depends on x. Take `den = x2 - x1`. The height at x is `y1 + (y2 - y1) × (x - x1) / den`.

The code keeps it as `num` over `den`, with no division. To compare two heights, it multiplies each `num` by the other `den`. Everything stays an integer, so nothing is rounded.

The picture below shows every check. Watch what happens to A and B after the object has left them.

<figure data-figure="scan"></figure>

### Why it ends, and why it is right

Nothing can stop the object before the highest prop under it, so each jump lands where the real fall does.

After a slide, the object is at the prop's lowest point. The whole prop is at that height or above. So that prop is never below the object again, and each prop is landed on at most once.

That is why the check must skip a prop at the object's own height. Without it, the first example lands on the same prop forever.

Picking the wrong prop also breaks it. On the test `lowest-prop-trap`, the lowest prop sends the object to x = 6. The higher one stops it first, and the answer is 0.

### Cost

There are at most `n` landings, and one last search that finds nothing. Each search checks all `n` props, so this is O(n²) time. That is about a million checks for 1,000 props. Only the position and the best prop so far are stored, so it is O(1) space.
