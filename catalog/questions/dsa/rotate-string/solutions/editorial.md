## Try every shift

A shift moves one letter, and you may shift as often as you like. So how many different strings do you have to check?

Shift a string of `n` letters `n` times, and every letter has gone round once. You are back at `s`. So only shifts 0 to `n - 1` can give anything new.

That makes a plain solution. If the lengths differ, return false, since a shift never adds or drops a letter. Otherwise build each shift: cut off the first `k` letters and put them behind the rest. Compare the result with `goal`.

The picture below does this on the first example. Watch the orange letters, which are the ones that moved to the end.

<figure data-figure="every-shift"></figure>

The last shift counts too. On `s = "xyz"` and `goal = "zxy"`, only shift 2 matches. A loop that stops one early returns false there.

### Cost

There are up to `n` shifts, and building and comparing each one takes up to `n` steps. That is O(n²) time. Each shift is a new string, so it takes O(n) space. At 100 letters this is about ten thousand steps, which is fast enough. But most of that work builds strings we throw away.

## Search inside s joined to itself

Moving the front letters behind the rest needs a copy of those letters after the end of `s`. So write `s` a second time, right after itself. Now the letters that would move are already there.

The picture below lays the same shifts under `s + s`. Watch the orange letters again: this time they are the start of the second copy.

<figure data-figure="shifts-inside"></figure>

So every shift of `s` is `n` letters in a row inside `s + s`. We don't have to build any of them. We search `s + s` once for `goal`. A piece of a string like this is called a substring, and every language has a search for one.

The next picture shows what that one search has to settle. The rows are now `goal`, laid at each start.

<figure data-figure="goal-inside"></figure>

### When there is no match

On the second example, `goal` has the right letters in the wrong order. No start fits, so one failed search rules out every shift.

<figure data-figure="no-match"></figure>

### Why it's correct

If `goal` is shift `k` of `s`, it stands in `s + s` from position `k`, so the search finds it. The other way round, take any `n` letters in a row from `s + s`. They run from some letter of `s` to its end, then carry on from its front. That is a shift.

The second half needs `goal` to be exactly `n` letters long. The picture below shows why, on the last example.

<figure data-figure="length-check"></figure>

A shorter `goal` breaks it too: `"bc"` is inside `"abcdabcd"`, but it is not a shift of `"abcd"`.

### Cost

The joined string has `2n` letters, so it takes O(n) space. The time is that of one search. Trying each start from scratch, as the picture does, is O(n²) again. A linear-time search such as KMP remembers which letters already matched, so it never rereads them, and that makes it O(n).

A built-in search may not promise that. In some languages it can take O(n²) steps on awkward strings, such as long runs of one letter. At 100 letters the difference doesn't matter.
