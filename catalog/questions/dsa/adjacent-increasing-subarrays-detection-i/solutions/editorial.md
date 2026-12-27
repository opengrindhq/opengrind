## Measure once, then look up each window

One rising window is easy to spot. We need two of them, one right after the other, and we don't know where the pair starts.

The simplest way is to try every start. Read the `k` values of the first window, then the `k` values of the second, and check that each value is larger than the one before it. If both windows rise, return true.

That is correct, and with at most 100 values it is fast enough. But there are up to `n` starts, and each one reads up to `2k` values. That is O(n·k) time, and most of it is repeated: windows that start side by side share nearly all their neighbours.

So compare each pair of neighbours once, and write down what we learn. Call a group of neighbours that rises at every step a **stretch**. For each value, we keep how many values the stretch ending there holds.

The number comes from the one before it. A larger value joins the stretch, so the number grows by 1. An equal or smaller value starts a new stretch, and a value alone counts as 1. Watch the number go back to 1 in the picture below, on `[9, 9, 1, 2, 3, 0]`.

<figure data-figure="measure"></figure>

### One number settles a window

**A window rises exactly when the stretch at its last value is at least `k`.** So each start needs only two lookups: index `a + k - 1` for the first window, and `a + 2k - 1` for the second.

The next picture tests every start on the same list, with `k` equal to 2. Look for a row with two greens.

<figure data-figure="every-start"></figure>

Every row has one window that rises, but no row has two. The answer is false.

### Why nothing is missed

If the stretch is at least `k`, it covers the whole window, so every step inside rises. If it is shorter, it began after the window's first value. The step into its beginning did not rise, and that step is inside the window. So the lookup is right both ways, and the loop tries every start with room for two windows.

Interviewers call such a stretch an increasing run, and these numbers run lengths.

### The traps

**Asking for exactly `k`.** A stretch can be longer than a window, and can even hold both. The picture below shows this on `[1, 2, 3, 4, 5, 6, 7, 8]` with `k` equal to 4.

<figure data-figure="both-rise"></figure>

**Stopping one start early.** The last start is `n - 2k`, and it must be tried. In that same list the last start is 0, the only one. A loop that leaves it out answers false.

**Letting equal values through.** With `>=` in place of `>`, the stretch grows where nothing rose. The picture below runs that slip on the first list.

<figure data-figure="equal-let-through"></figure>

When `k` is 1, every window holds one value, so every window rises and the answer is always true. The code needs no special case, because every stretch is at least 1.

### Cost

The first loop makes one comparison for each value after the first. The second does two lookups for each start. Together that is O(n) time, whatever `k` is. The list of stretches holds one number for each value, so the extra space is O(n).
