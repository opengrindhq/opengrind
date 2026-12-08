## Fewest long-enough copies, then one more

Let `m` be the fewest copies of `a` whose joined string is at least as long as `b`. That is `m = ceil(|b| / |a|)`.

Fewer than `m` copies can never hold `b`, because they are too short. So the answer is at least `m`.

Now look at where a match can start. Take any match, and let `s` be its start position. Move the start back by whole copies until it lies inside the first copy, so `s < |a|`. The match then ends before `(m + 1) × |a|`, because `b` is no longer than `m × |a|`. So the match fits inside `m + 1` copies. If `b` appears with any number of copies, it appears with `m + 1` copies as well.

That leaves two counts to test: `m` and `m + 1`. Try `m` first, then `m + 1`, and return the first that contains `b`. If neither does, no number of copies works, so return -1.

On example 1, `a = "xyz"` and `b = "zxyzxy"`: `|b| = 6`, so `m = 2`. Two copies, `xyzxyz`, do not contain `b`. Three copies, `xyzxyzxyz`, do: the match starts at index 2. The answer is 3.

Time is O(|a| + |b|) with a linear-time search such as KMP. The built-in search used in the code is fast in practice. The joined string has at most about 2 × |a| + |b| letters, so it stays about as long as the input.
