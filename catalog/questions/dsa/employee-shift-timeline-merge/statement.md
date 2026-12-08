Each shift is one employee working from a start time up to, but not including, an end time. You are given three lists of the same length. `names[i]` is the employee for shift `i`, and that shift runs from `starts[i]` to `ends[i]`.

Find every stretch of time that somebody is working, and who is working in it. Collect all the start and end times, sort them, and remove duplicates. These are the break times. Take each pair of neighbouring break times. If at least one shift covers that whole stretch, it is a segment, and the shifts covering it give its names. Do not merge neighbouring segments, even when they have the same names.

Return the segments in order of time. Each segment is one string in the form `start end names`: the start time, the end time and the names, separated by single spaces. The names are sorted in ordinary string order and joined by commas with no spaces. If one employee has two shifts covering the stretch, that name appears twice. Stretches that nobody works are left out.

## Constraints

- `0 <= names.length == starts.length == ends.length <= 100000`
- Each name is 1 to 8 lowercase letters.
- The returned segments list at most `1000000` names in total (counting repeated names), so the answer stays small enough to return.
- `0 <= starts[i] < ends[i] <= 10^9`
