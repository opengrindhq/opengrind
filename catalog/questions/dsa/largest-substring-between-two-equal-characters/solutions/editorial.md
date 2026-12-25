## Compare every pair of positions

A letter can appear many times, and any two of its copies make a gap. We want the longest gap, but we don't know which letter or which two copies give it.

The simplest way is to try every pair of positions `i` and `j`, with `i` before `j`. When the letters are equal, the gap is `j - i - 1`. The two letters are not part of their own gap, which is why we take off that last 1. Keep the longest gap in `best`.

Start `best` at -1. A gap can be 0, so 0 would wrongly say that some letter repeats.

The picture below walks `axaya`. The grid beside the string has a cell for every pair, and each step settles one cell.

<figure data-figure="each-pair"></figure>

Nothing is missed, because every pair is compared. The time is O(n²). At the limit of 300 letters that is 44,850 pairs, which is still quick. The space is O(1).

## Walk once, at most one measurement per position

Stand at one position and look left for the same letter. There may be several copies. All their gaps end where we stand, so the copy farthest to the left gives the longest one. That is always the letter's first copy.

So we store one position for each letter: its first. Walk the string once, and at each position `i`:

1. If the letter is not in the table, store it with position `i`.
2. If it is there, measure the gap from the stored position, and keep it if it beats `best`. Leave the stored position alone.

The picture below runs this on the same string. The brute force settled one cell at a time, and this settles a whole column. Watch the last `a`. It has two earlier copies, and only the one at position 0 is measured.

<figure data-figure="first-copy"></figure>

A table that finds a value by its key like this is called a hash map. With only 26 possible letters, an array of 26 numbers does the same job, and the C++ and Java code use one.

### Why nothing is missed

Take the pair with the longest gap, and call its right position `j`. When the walk reaches `j`, it measures from that letter's first copy. No other copy is farther left, so this gap is at least as long as any that ends at `j`. The longest gap is therefore measured.

If no letter repeats, nothing is ever measured and `best` is still -1.

### Two near-misses

**Storing the latest position instead of the first.** Each copy is then measured only from the one just before it. The picture below runs that on `axaya`, where the right answer is 3.

<figure data-figure="nearest-copy"></figure>

**Forgetting to take off 1.** On `vv` the two letters are side by side, so the gap is 0. Plain `j - i` gives 1.

### Cost

Each position takes one lookup and at most one store or one measurement, so the time is O(n). The table never holds more than 26 letters, so the space is O(1). At 300 letters both approaches are fast. The single walk is what still works on a much longer string.
