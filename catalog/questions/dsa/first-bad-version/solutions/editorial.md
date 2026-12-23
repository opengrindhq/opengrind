## Check versions one by one

The first bad version looks just like any later bad one. A check says "bad" for both, so one bad check is not an answer by itself.

The simplest way avoids that problem. Check version 1, then 2, then 3, and stop at the first bad one. Every version before it was checked and is good, so it must be the first.

The picture below walks the first example. Count how many versions each check rules out.

<figure data-figure="one-by-one"></figure>

This is correct, but each good check rules out only one version. With 2 billion versions, and only the last one bad, it takes 2 billion checks. That is O(n) time. It stores one number, so space is O(1).

## Halve the range until one version is left

The versions change from good to bad once, and never back. So a check tells us about more than the version we picked.

The picture below checks two versions. Watch which ones each check crosses out, and which one it leaves.

<figure data-figure="one-check"></figure>

The two answers are not mirror images. A good version can't be the answer, so it goes with everything before it. A bad version might be the first bad one, so it stays.

So keep a range, `lo` to `hi`, that always holds the first bad version. Check the middle one, `mid`:

- If `mid` is good, move `lo` to `mid + 1`.
- If `mid` is bad, move `hi` to `mid`.

Repeat until `lo` and `hi` meet. This is binary search, used to find where a yes-or-no answer changes. Step through the first example below.

<figure data-figure="halve"></figure>

Three checks are enough here, where checking in order took six.

### Why the last one left is the answer

No version is ruled out unless it can't be the first bad one. At least one version is bad, so the first bad one is always still in the range. When the range holds one version, that is the answer.

It needs no final check, even if nobody looked at it. The picture below runs the third example, where only the last version is bad.

<figure data-figure="never-checked"></figure>

The loop runs while `lo < hi`, and it always ends. The middle is rounded down, so `mid` is always below `hi`. That means moving `hi` to `mid` makes the range smaller, even with two versions left.

### Three traps

**Dropping a bad middle.** Many binary searches move `hi` to `mid - 1`. Here that can throw the answer away. The picture below does it with seven versions, where version 4 is the first bad one.

<figure data-figure="dropped-middle"></figure>

**Stopping at any bad version.** With ten versions and version 2 the first bad one, the first check looks at version 5. It is bad, but it isn't the first.

**Adding two large ends.** In C++ and Java, `lo + hi` can pass the largest 32-bit integer when `n` is near the limit. Write the middle as `lo + (hi - lo) / 2`, which never goes above `hi`.

### Cost

Each check leaves at most half of the range, rounded up. Even for the largest `n`, about 2 billion, one version is left after at most 31 checks. That is O(log n) time. We store only `lo`, `hi` and `mid`, so space is O(1).
