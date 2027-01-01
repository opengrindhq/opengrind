## Check each window

Two neighboring substrings look almost the same, yet one may repeat a letter and the other may not. So every substring of length `k` needs its own check.

Call each of these substrings a window: a stretch of `k` letters, named by where it starts. The simplest method takes each window in turn and puts its letters in a set, which keeps one copy of each. If the set holds `k` letters, nothing repeats, and the window counts.

The picture below does this for the second example, with `k = 4`. Watch how much of the grid turns orange: those letters were already read for an earlier window.

<figure data-figure="every-window"></figure>

This is correct, because no window is skipped. But there are `n - k + 1` windows, and each costs `k` steps. That is O(n × k) time. Copying a window takes O(k) space.

With 100,000 letters and `k = 5,000`, it reads about 475 million letters. That is too slow.

## Slide with letter counts

Put two neighboring windows side by side. They share all but two letters: the first of the old window, and the last of the new one. So when the window moves one place, one letter enters and one leaves.

Keep a hash map of counts, with an entry for each letter in the window that says how many copies are inside. Add 1 for the letter that enters, and take 1 off for the letter that leaves. When a count reaches 0, remove its entry.

Now the number of entries is the number of different letters in the window. The window holds `k` letters, so nothing repeats exactly when there are `k` entries.

The picture below uses the same example. Watch the two rows of counts. When the last `r` leaves, its entry goes. When an `e` leaves, its entry stays, because another `e` is still inside.

<figure data-figure="slide"></figure>

This method is called a sliding window, here one of fixed size.

### Why nothing is missed

The counts start empty, and each step makes the only two changes the window goes through. So they always describe exactly the letters inside. Every substring of length `k` is the window at some step, so each one is judged once.

Before the window is full, the code judges nothing.

### Two ways the counts go wrong

- **Nothing leaves the counts.** Letters from long ago keep blocking good windows. The picture below shows it on `zzzabc`.
- **A set in place of the counts.** A set can't say that a second copy is still inside. In `treetop` with `k = 4`, one `e` leaves and takes the only record of `e` with it. The code then turns down `etop` and returns 0, not 1.

<figure data-figure="stale"></figure>

### Cost

Each letter enters once and leaves at most once, and each update takes constant time. That is O(n) time, whatever `k` is. There are at most 26 different letters, so the counts take O(1) space.

The same limit gives a shortcut: when `k` is above 26, some letter must repeat, so the answer is 0.
