## Try every edit

The strings may differ almost anywhere, and we don't know where the one edit is.

Look at the lengths first. One edit changes the length by at most one, so a bigger gap means `false`.

If the lengths differ by one, only one kind of edit can help: a letter has to go from the longer string or join the shorter one. These are the same thing seen from two sides, so we always drop from the longer string. If the lengths match, only a replacement can help.

The simplest way is to try the edit at every position. The picture below does this for `cold` and `could`. Each row of the grid is `could` with one letter dropped. Watch where each row fails.

<figure data-figure="every-drop"></figure>

For equal lengths, the code tries each position as the one replacement: that place must differ, and all the others must match.

It is correct, because no position is skipped. But there can be about `n` positions, and each may read up to `n` letters. That is O(n²) time, up to 100 million reads for 10,000 characters. The space is O(1).

## Walk both strings to the first mismatch

Every row above starts over from the front. Yet the two strings themselves show where to look: at the first place where they differ.

<figure data-figure="one-place-left"></figure>

If one edit works at all, it works at the first difference. So the algorithm is:

1. If the lengths differ by more than one, return `false`. Swap if needed, so `s` is never the longer string.
2. Walk both strings from the front while the letters match. If `s` ends first, return `true` only if `t` has one character left.
3. At the first difference, skip one letter. If `t` is longer, skip it in `t` only. If the lengths match, skip that place in both.
4. Compare everything after it. Return `true` only if it all matches.

Walking with one index in each string is called two pointers. The picture below runs it on the same strings. The brute force started over for every row; this never goes back.

<figure data-figure="skip-one"></figure>

### Same length

A replacement moves nothing, so each letter faces the same partner before and after. The place that differs is the only place the edit can be.

<figure data-figure="skip-both"></figure>

### Why the rest must be checked

A first difference only says where the edit goes. It doesn't say that one edit is enough. On `xyz` and `xzy`, the letters after it differ too.

<figure data-figure="second-difference"></figure>

Code that returns `true` at the first difference gets this wrong. It also accepts `abc` and `cba`.

### When no place differs

The walk may use up `s` without finding a difference. Then the answer depends on what is left of `t`.

<figure data-figure="runs-out"></figure>

If `t` has one character left, that is the one edit. If nothing is left, the strings are equal. They need no edit, so the answer is `false`.

### Cost

The walk and the check after it read each character at most once. That is O(n) time. Beyond the two strings, the code stores a few positions and characters, so the extra space is O(1).
