## Shift every letter in every range

One shift is easy to apply. The trouble is that a range can cover the whole string, and there can be thousands of shifts.

Start with the direct way. Take the shifts in order, and move every letter from `start` to `end` one step.

The picture below runs this on the fourth example, `gymcap` with four shifts. Each blue cell is one letter moved. Watch letter 3: it moves forward, then back, and ends where it began.

<figure data-figure="move-every-letter"></figure>

This does exactly what the question says, so it is correct. But 50,000 shifts over 50,000 letters can need 2.5 billion moves. That is O(n × m) time, for `n` letters and `m` shifts. The copy of the string takes O(n) space.

## Add each shift at its ends and sweep once

A letter doesn't care which shift came first. Each one adds a step forward or a step back, so only the sum matters. Call that sum the letter's net shift.

Every letter in a range gets the same step. So, going from left to right, a shift changes the net shift in only two places. It starts counting at `start`, and it stops counting just past `end`.

So don't move any letters yet. Keep an array `changes`, where each box says how much the net shift differs from the letter before. For each shift, `step` is 1 for forward and -1 for back. Add `step` at `start`, and take it away at `end + 1`.

The picture below records the same four shifts. Watch the last step, where one range has just ended and another starts at the same letter.

<figure data-figure="two-boxes"></figure>

Box 4 needs both changes, so we add to a box and never overwrite it. A range can also end at the last letter. That is why `changes` has one extra box.

Now walk the string once with a running total, `net`. Add one box at each letter, then move the letter by `net`. In the picture below, compare `net` with the blue column of steps above it.

<figure data-figure="one-walk"></figure>

An array of changes like this is called a difference array. The running total over it is a prefix sum: the sum of every box up to this one.

### Why the total is right

Take one shift and one letter. Before `start`, the shift has added nothing to `net`. From `start` to `end`, it has added its step. Past `end`, it has added the step and taken it away, which makes 0. So `net` counts exactly the shifts that cover this letter.

The step must come off after `end`, not at it. On `abcde` with one forward shift on letters 1 to 3, taking it off at 3 leaves the `d` unmoved. The answer is `acdee`.

### Wrapping around the alphabet

Number the letters from 0 for `a` to 25 for `z`, and add `net`. The sum can fall outside 0 to 25, and it can be far outside. With 52 forward shifts on one `a`, it is 52, two full laps.

So don't add or take off 26 only once. Take the remainder after dividing by 26. In Python, `%` never gives a negative result here. In C++, Java and JavaScript it can, so add 26 and take the remainder again.

### Cost

Each shift writes two boxes, however wide it is. The walk then reads one box for each letter. That is O(n + m) time. The `changes` array has `n + 1` boxes, so it takes O(n) space.
