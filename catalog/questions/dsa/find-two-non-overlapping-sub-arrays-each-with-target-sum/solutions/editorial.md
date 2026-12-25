## Find every matching run, then try every pair

There are two jobs here. First find the runs that add up to `target`. Then choose two that share no position. The two shortest may overlap, so you can't just take those.

Start with the runs. Walk right from every start, adding numbers, and stop when the sum reaches or passes `target`. The picture below does this on `arr = [1, 1, 2, 2, 4, 1, 4]` with `target = 4`. The grid has a cell for every run: its row is the start, its column the end.

<figure data-figure="every-run"></figure>

Now compare every two matching runs. If they share no position, add their lengths and keep the smallest total.

<figure data-figure="every-pair"></figure>

It is correct, because no run and no pair is skipped. But both halves can be slow. If the target is never reached, 100,000 numbers take about 5 billion additions. If every number is a match by itself, there are about 5 billion pairs. That is O(n² + m²) time and O(m) space, where `m` is the number of matching runs.

## Shortest run so far, then pair it with the next run

In any allowed pair, one run comes later. Fix that run, and ask which earlier run should go with it.

<figure data-figure="one-partner"></figure>

So for each position we need one number: the length of the shortest matching run that has finished by there. Call that record `shortest_by`.

### First pass: fill the record

Keep a window, the run from `left` to `right`, and its sum. Take in one number on the right. While the sum is above `target`, drop the left number. If the sum is now exactly `target`, the window is a match. Moving both ends forward like this is called a sliding window.

In the picture below, watch the grid. The first approach settled it one row at a time and added the same numbers again. The window settles one column per step.

<figure data-figure="record"></figure>

### Second pass: pair each run

Slide the same window again. When it matches, its partner must finish before `left`. The box at `left - 1` already holds the shortest length, so one look is enough.

<figure data-figure="pair-up"></figure>

### Why nothing is missed

Every number is positive, so a longer run always adds up to more. That gives two facts.

- **Dropping a start is safe.** Its sum has passed `target`, and later ends only add more.
- **At most one match ends at each position.** Anything shorter adds up to less, and anything longer to more. So the window finds every match.

Every allowed pair has a later run, and the second pass gives each one its shortest partner. So the best pair is found.

### The traps

The partner's box must be the one before the window starts. One tempting version keeps a single shortest length and updates it before pairing. The picture below runs it on `arr = [1, 2, 1, 1]` with `target = 3`.

<figure data-figure="own-partner"></figure>

Don't fix the earliest run and look for a partner after it, either. On `arr = [1, 1, 1, 2, 3]` with `target = 3`, the first run to finish is three long. That gives 4, but `[1, 2]` with `[3]` gives 3.

### Cost

In each pass, a number enters the window once and leaves at most once. That is at most `2n` moves per pass, so the time is O(n). The record has one box for each position, so the space is O(n).
