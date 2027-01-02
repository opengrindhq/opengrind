## Fix one letter, then start again

The strings can be long, and the letters that differ can be anywhere. We need the fewest changes that turn `b` into `a`, so we can compare that number with `k`.

The direct way is to make the changes. Read from the left to the first position where `b` differs from `a`, and fix that letter. Then start again from the left. Stop when the strings are equal.

The picture below does this on the second example, `hello` and `world` with `k = 3`. Each row of the grid is one scan. Watch the blue cells: those letters already match, and every scan reads them again.

<figure data-figure="fix-first"></figure>

It is correct, because every change fixes a letter that was wrong. But with `n` letters there can be `n` changes, and each one may read up to `n` letters again. That is O(n²) time. The changed copy of `b` takes O(n) space.

## Count the mismatches

Fixing position 0 never affects position 4. A change touches one position only, so each position can be judged alone. If the two letters match, it costs nothing. If they differ, it costs exactly one change.

So we don't have to build the new string, or go back. Read both strings once, side by side, and count the positions that differ. This count is called the Hamming distance.

The picture below runs it on the same strings. Each orange position takes the next numbered change. Watch the last one: it needs change 4, and `k` stops at 3.

<figure data-figure="one-pass"></figure>

### Why it's correct

The count is enough, because changing each differing letter of `b` to the letter in `a` makes the strings equal. Fewer can't work. One change fixes at most one position, so some position would stay wrong.

The last comparison is where a near-miss breaks. "At most `k`" means using every change is allowed, so the test is `mismatches <= k`. The first example needs one change and has `k = 1`:

<figure data-figure="exact-limit"></figure>

With `<` in place of `<=`, `a = "xyzzy"`, `b = "xyzzz"`, `k = 1` returns `false`, but the answer is `true`.

### Cost

Each position is compared once, so this is O(n) time. Only the count and the current position are stored, so it is O(1) space.
