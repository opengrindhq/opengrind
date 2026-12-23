## Try every choice, letter by letter

Finding one way to spell `t` is easy: take each letter at the first place it appears. But we need every way, and one letter of `s` can be part of many of them.

So walk through `s` and give each letter its two choices. Skip it, or use it if it is the letter `t` needs next. The two choices never share a way, because one uses this position and the other doesn't. So add the two counts.

Step through the picture, which spells `aa` from `baaa`. The box being finished is purple, or orange when it has come up before. A green box has picked all of `t`, so it counts as 1 way. A red box has too few letters left, so it counts 0. Watch for the two orange boxes, which are the same box worked out twice.

<figure data-figure="every-choice"></figure>

No way is missed, because every way is one path of choices. But a box depends only on two numbers: how many letters of `s` are passed, and how many of `t` are picked. Different paths reach the same two numbers, and each path does the work again.

In the worst case every letter doubles the paths, so the time is O(2^n) for `n` letters in `s`. The space is O(n), for the depth of the calls.

## One count per prefix of t, updated letter by letter

There are few different boxes, so work out each count once. We can also do it without recursion, by reading `s` from the start.

A prefix is a beginning of a string. For each prefix of `t`, keep the number of ways to spell it from the letters read so far. When the next letter arrives, a prefix can be spelled in two kinds of way:

- **Without the new letter:** the count it already had.
- **Ending on the new letter,** if the prefix ends in that letter: the count of the prefix one letter shorter.

Add the two. The empty prefix always has 1 way, which is to pick nothing.

The picture below spells `bee` from `beebeep`. Each row is the counts after one more letter. The blue counts are the ones read from the row above.

<figure data-figure="counts"></figure>

This misses nothing. Every way either uses the new letter as its last one or doesn't use it, never both.

### Why the longest prefix goes first

The code keeps one row, `ways`, and changes it in place. So the order matters. The count for `bee` must read the count for `be` from before this letter. Going from the longest prefix down does that: `bee` changes first, then `be`.

The next picture goes the other way, from the shortest up. Now `bee` reads the orange count in its own row, which has just changed.

<figure data-figure="wrong-order"></figure>

It counts 13 ways, and the answer is 7. Test `three-in-a-row` catches the same mistake: for `baaa` and `aa` it returns 6, not 3. It stays hidden when `t` never has the same letter twice in a row.

### Cost

Each of the `n` letters of `s` looks at each of the `m` prefixes of `t` once. That is O(n · m) time, at most a million small steps. The one row has `m + 1` counts, so the space is O(m).

This is dynamic programming: each count is built from smaller counts that are already known.
