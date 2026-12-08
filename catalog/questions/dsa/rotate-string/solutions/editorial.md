## Try every shift

If the lengths differ, the answer is no. Otherwise build each shift of `s` in turn: move the first `k` letters to the end, for `k` from 0 to `n - 1`. Compare each one with `goal`, and stop at the first match.

There are only `n` shifts, and each is `n` letters long, so the work is O(n²) time and O(n) space. With strings of at most 100 letters, that is about ten thousand letter comparisons, so this is fast enough at these limits.

## Search inside s joined to itself

If the lengths differ, the answer is no. Otherwise, join `s` to itself and look for `goal` inside the result.

Every shift of `s` is a piece of `s + s` that starts inside the first copy and is `n` letters long. So if `goal` is a shift, the search finds it. And if the search finds `goal`, it is a piece of `s + s` of length `n`, which is a shift. The length check matters, because a longer goal can fit inside `s + s` without being a shift.

On the first example, `s = "hello"` and `goal = "ohell"`. The joined string is `hellohello`. Counting from 0, the letters from index 4 are `o`, `h`, `e`, `l`, `l`, which is `goal`. So the answer is yes.

The search is linear in the length of `s + s` when it uses a linear-time method, so the time is O(n) and the space is O(n).
