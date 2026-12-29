## Build every rotation

A string of 100,000 letters has 100,000 rotations, and `t` could sit anywhere in any of them. Where do you look?

Start with the plain way: build every rotation. The rotation that begins at letter `k` of `s` is the letters from `k` on, with the first `k` letters moved behind them.

You don't have to look all through each one. Suppose `t` sits further inside a rotation. Rotate until its first letter is at the front, and `t` begins that rotation. So compare `t` only with the front of all `n` rotations.

The picture below does this on the first example. Watch the front of each row: only the last rotation begins with `t`.

<figure data-figure="every-rotation"></figure>

That last rotation counts. A loop that stops one early returns false on this example.

### Cost

There are `n` rotations, and building each one copies `n` letters. That is O(n²) time. One rotation is held at a time, so it takes O(n) space. At 100,000 letters this is about 10 billion copied letters, which is too slow. Most of them are copied again and again.

## Search inside the doubled string

A rotation reads `s` from some letter to its end, then carries on from the start. So write `s` a second time, right after itself. Now the letters that would move are already there.

The picture below lays the same rotations under `s + s`. Watch the orange letters, the ones that moved: in the top row they are the start of the second copy.

<figure data-figure="rotations-inside"></figure>

Every rotation is `n` neighbouring letters of `s + s`. So we don't build any of them. We check that `t` is no longer than `s`, then search `s + s` once for `t`. Every language has a built-in search for a substring.

The next picture shows what that one search has to settle. The rows are now `t`, laid at each start.

<figure data-figure="t-inside"></figure>

### When there is no match

On the second example, `t` is `rtu`. All its letters are in `s`, in the same order, but `s` has another letter between `r` and `t`. No start fits, so one failed search rules out every rotation.

<figure data-figure="no-match"></figure>

### Why it's correct

If `t` is inside a rotation, it is inside `s + s`, because the whole rotation is. So the search never misses it.

The other way round, suppose the search finds `t`. If it begins in the second copy, the same letters stand in the first. So take a match that begins in the first copy, and read on until you have `n` letters. That is a rotation, and `t` is at its front.

This works only if `t` has at most `n` letters. The picture below shows a longer one, from the last example.

<figure data-figure="length-check"></figure>

### Cost

The joined string has `2n` letters, so it takes O(n) space. The time is that of one search. A linear-time search such as KMP remembers which letters already matched, so it never rereads them. With `m` letters in `t`, that makes O(n + m).

A built-in search may not promise that. In some languages it starts again at each place, which can take O(n × m) steps on long runs of one letter. In an interview, say which one you rely on.
