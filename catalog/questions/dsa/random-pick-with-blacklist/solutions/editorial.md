## Draw until the value is free

Picking a random value is easy. The hard part is avoiding the blacklist while keeping every free value equally likely.

The simplest way is to draw from all `n` values and look at the result. If it is blacklisted, throw it away and draw again. This is called **rejection sampling**.

Keep the blacklist in a hash set, which answers "is this value in it?" in one step. The picture below makes four picks with `n = 9` and `blacklist = [2, 7, 0, 5]`. Watch the third pick, which needs two draws.

<figure data-figure="redraw"></figure>

It is fair, because no draw prefers one free value to another. Throwing away the others doesn't change that.

### Cost

The set takes O(k) time and space, where `k` is the length of the blacklist. A pick needs `n / (n - k)` draws on average. That is under 2 while less than half of the values are blacklisted.

It gets bad when almost everything is. In the test `all-but-one-large`, one value in 100,000 is free. Each pick needs about 100,000 draws, and there are 20,000 picks.

## Draw from the free range and remap the blacklisted values

There are `n - k` free values. So draw from only that many values, 0 to `n - k - 1`, and give each draw its own free value to return.

Most draws can return themselves. The picture below shows which ones can't, and what is left over for them.

<figure data-figure="counts"></figure>

The two counts always match. If `j` of the draws are blacklisted, only `n - k - j` free values lie among the draws. There are `n - k` free values in all, so exactly `j` lie past them.

So give each blacklisted draw one of those values as its stand-in. Do it once, in the constructor, and keep the stand-ins in a hash map from draw to stand-in. The picture below builds it. Watch the search for a stand-in: it moves only forward, and it skips blacklisted values.

<figure data-figure="pair"></figure>

Now a pick draws once and looks the draw up. If it has a stand-in, return that. If not, the draw is free, so return the draw itself.

<figure data-figure="pick"></figure>

### Why it's fair

All `n - k` draws are equally likely. Each free value is the answer for exactly one of them: itself if it lies among the draws, or the draw it stands in for. So each free value comes back with chance 1 in `n - k`.

### Two traps

**A stand-in that is itself blacklisted.** The values past the draws are not all free. With `n = 5` and `blacklist = [1, 3]`, the draws are 0 to 2, and the first value past them is 3. Without the skip, a draw of 1 returns 3. The test `remap-trap` catches this.

**Stepping on to the next free value.** It is tempting to draw from all `n` values and move a blacklisted draw up to the next free one, going round at the end. Every answer is allowed, but the picture below shows that they are not equally likely.

<figure data-figure="next-free"></figure>

### Cost

The constructor reads the blacklist and moves the search past at most `k` values. That takes O(k) time on average, even when `n` is a billion. The set and the map take O(k) space. Each pick is one draw and one lookup, O(1) time on average.
