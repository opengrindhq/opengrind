You are given three lists of the same length that describe work shifts. The employee `names[i]` works shift `i` from time `starts[i]` up to, but not including, time `ends[i]`. Shifts come in any order, and one employee can have several, even at the same time.

Every start or end of a shift is a break time. Sort the break times and drop repeats. Each pair of neighbouring break times bounds a stretch. A stretch is a segment if at least one shift covers it. Leave out the stretches that nobody works.

<figure data-figure="question"></figure>

Return the segments in order of time. Each one is a string in the form `start end names`, separated by single spaces:

- `start` and `end` are the two break times.
- `names` lists the employee of every shift that covers the stretch, sorted in ordinary string order and joined by commas with no spaces. If two shifts of one employee cover it, that name appears twice.

Do not merge neighbouring segments, even when they have the same names. If there are no shifts, return an empty list.

## Constraints

- `0 <= names.length == starts.length == ends.length <= 100000`
- Each name is 1 to 8 lowercase letters.
- `0 <= starts[i] < ends[i] <= 10^9`, and all times are integers.
- The returned segments list at most `1000000` names in total, counting repeated names.
