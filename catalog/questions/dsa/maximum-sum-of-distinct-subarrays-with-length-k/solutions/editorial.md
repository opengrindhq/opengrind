## Check every run of k values

A run has to pass a test before its sum matters: no value may appear in it twice. So the run with the largest sum may be one we have to throw away.

The simplest method takes each starting position in turn and reads the `k` values from there. Put them in a set, which keeps one copy of each value. If the set holds `k` values, nothing repeats, and the sum is compared with the best so far.

The picture below does this for the fourth example, with `k = 3`. The grid has one row for each run. Watch how much of it turns orange: those values were already read for an earlier run.

<figure data-figure="every-run"></figure>

The two largest sums, 24 and 20, are crossed out because the 9 repeats. The answer is 16.

This is correct, because no run is skipped. But there are `n - k + 1` runs, and each costs `k` steps. That is O(n × k) time, and O(k) space for the set. With 100,000 values and `k = 50,000`, it reads about 2.5 billion values.

## Slide a window of k values and count each value

Put two neighboring runs side by side. They share all but two values: the first of the old run, and the last of the new one. So when we move one place, one value enters and one leaves.

The sum is easy to keep up to date: add the value that enters, and take off the one that leaves. The test for repeats needs something more. Keep a hash map of counts, with an entry for each value in the window that says how many copies are inside. When a count reaches 0, remove its entry.

Now the number of entries is the number of different values in the window. The window holds `k` values, so nothing repeats exactly when there are `k` entries.

The picture below uses the same example. Watch the two rows of counts. When the first 4 leaves, its count drops to 1 and its entry stays, because the other 4 is still inside.

<figure data-figure="slide"></figure>

This method is called a sliding window, here one of fixed size.

### Why nothing is missed

The sum and the counts start empty, and each step makes the only two changes the window goes through. So they always describe exactly the values inside. Every run is the window at some step, so every run is judged. The best starts at 0, which is already the answer when no run counts.

Before the window is full, it holds fewer than `k` values. It can't have `k` entries, so no short run gets in.

### Two ways the counts go wrong

- **Nothing leaves the counts.** Then values from long ago keep blocking good runs. The picture below shows it on another list.
- **A set in place of the counts.** A set can't say that a second copy is still inside. In `[1, 1, 2, 3]` with `k = 3`, the first 1 leaves and takes the only record of 1 with it. The code then turns down 1, 2, 3 and returns 0, not 6.

<figure data-figure="stale"></figure>

### Cost

Each value enters once and leaves at most once, and each update takes constant time on average. That is O(n) time, whatever `k` is. The counts briefly hold up to `k + 1` entries, so the space is O(k).

The sum can pass 5 billion: 100,000 different values, from 1 to 100,000. That doesn't fit in 32 bits, so use a 64-bit integer.
