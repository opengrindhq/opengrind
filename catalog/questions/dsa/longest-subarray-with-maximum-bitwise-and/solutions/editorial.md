## Try every piece

The question asks for two things at once: the best AND, and the longest piece that gives it. We don't know either, so the simplest way is to measure every piece.

Pick a start. Make the piece one number longer at a time, and keep its AND in `acc`. Adding a number takes one operation: `acc &= nums[j]`. A higher AND than any before replaces both `best_and` and `best_len`. An equal AND keeps the longer length.

The picture below does this for `[3, 1, 3]`. The grid has a cell for every piece. Watch what happens to the AND each time a piece grows.

<figure data-figure="every-piece"></figure>

No piece is skipped, so the answer is right. But a list of `n` numbers has `n × (n + 1) / 2` pieces. For 100,000 numbers that is about five billion, so the time is O(n²), which is too slow. The extra space is O(1).

## One pass over the list

In that grid, no AND rose when its piece grew. The picture below shows why, on the first example, `[2, 6, 6, 1, 6]`.

<figure data-figure="only-loses"></figure>

**An AND is never larger than any number in its piece.** It can only hold ones that every number has. Two facts follow:

- The best AND is the largest number in the list, `top`. No AND can be larger, and `top` alone reaches it.
- A piece reaches `top` only if every number in it equals `top`. One smaller number pulls the AND below.

So we don't need any AND. We need the longest stretch of neighbours that all equal `top`. Call such a stretch a run.

First find `top`. Then read the list once with two counters. `run` is the length of the run that ends at the current number. It grows by one when the number equals `top`, and goes back to 0 when it doesn't. `best` is the largest `run` so far.

Watch the grid below. Every piece ends up green or crossed out, yet the code never works out an AND.

<figure data-figure="one-pass"></figure>

### Why it never misses

A piece that holds a smaller number can't reach `top`, so crossing it out is safe. Every other piece is made of `top` alone. The longest one that ends at a number has exactly `run` numbers, and `best` checks `run` at every number.

### Two traps

**Counting every copy of the largest number.** In `[3, 1, 3]` there are two 3s, but the piece that holds both also holds the 1, so its AND is 1. The answer is 1, not 2. The test `spread-maximum` catches this.

**Updating `best` only at a smaller number.** If the list ends first, the last run is lost. The picture below shows it on the test `trailing-run`.

<figure data-figure="late-record"></figure>

Comparing `run` with `best` at every number avoids this. It also covers a list where all numbers are equal, since nothing ever ends that run.

### Cost

One pass finds `top` and one pass counts, so the time is O(n). For 100,000 numbers that is about 200,000 steps, not five billion. Three variables are kept, so the extra space is O(1).
