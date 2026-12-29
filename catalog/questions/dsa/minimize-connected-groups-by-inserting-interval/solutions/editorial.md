## Try every starting group

The new interval can go anywhere on a line of a billion points. We need a short list of places worth trying.

First, find the groups we start with. Take the intervals by where they start. An interval joins the last group if it starts by that group's end. Otherwise there is a gap, and it opens a new group. Watch the last group's end in the picture below.

<figure data-figure="make-groups"></figure>

Joining keeps the larger of the two ends. A short interval inside a long one must not pull the group's end back.

Now insert. Groups joined by one interval always stand next to each other, because it covers everything between them. Call them a run of groups. Joining `size` groups leaves one, so we want the longest run.

Say the run starts at group `i`. The new interval has to touch group `i`, so it can start no later than that group's end. Starting exactly there gets it furthest right, to `reach`, the end of group `i` plus `k`. Every group that starts by `reach` is joined.

That leaves one place to try for each group. The picture below tries them all. Each step places the new interval, in orange, at the end of one group. The grid keeps the checks, one row for each first group.

<figure data-figure="try-starts"></figure>

This is correct, because the best run starts at some group and we try every one. But each row starts its checks again from its own first group. Sorting `n` intervals takes O(n log n) time. With `g` groups and a large `k`, the checks add O(g²). For 100,000 groups that can be about 5 billion checks. The sorted list and the groups take O(n) space.

## Merge, then slide a window over the groups

Look down the grid's columns. A group in reach from one start is in reach from the next start too.

The reason is short. The next group ends further right, so its `reach` is further right as well. **The right end of the run never has to go back.**

So keep `j`, the last group in reach. When the first group moves from `i` to `i + 1`, leave `j` where it is and check on from there. The picture below repeats the same six starts. Watch for the blue cells: they are groups the code never checks again.

<figure data-figure="slide"></figure>

The longest run joins groups 1 to 4, with a new interval from 12 to 24. The six groups shrink to `6 - 4 + 1 = 3`.

This is a sliding window over the groups, moved by two pointers, `i` and `j`. Sometimes a group reaches nothing, and `i` steps past `j`. Then `j` is pulled up to `i`, so the run holds that one group.

### Why nothing is missed

For each first group, `j` stops at the last group in reach. Everything before it is in reach too, and the group after it starts too far. So each `size` is the longest run from that start, and `best` is the longest of all.

Two details break near-misses:

- **A group starting exactly at `reach` counts.** Take `[0, 1]` and `[3, 4]` with `k = 2`. The new interval `[1, 3]` touches both, so the answer is 1. Testing with `<` instead of `<=` returns 2.
- **Measure from the end of the run's first group, not gap by gap.** Take single points at 0, 10, 20 and 30 with `k = 10`. Each gap alone fits, but one interval can cross only one of them. The answer is 3, not 1.

### Cost

Sorting takes O(n log n) time. After that, `i` and `j` each move right at most once per group, so the slide is O(n). Sorting decides the total: O(n log n). The sorted copy and the groups take O(n) space.
