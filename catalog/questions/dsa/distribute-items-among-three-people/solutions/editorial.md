## Try every split

The rule is about the largest share, and any of the three people may hold it. Two people may also tie for it, or all three.

The simplest way is to look at every split. Give person 1 a count `a` and person 2 a count `b`. Person 3 gets what is left, `c = n - a - b`. Then find the largest share and see how many people hold it. The split counts when the answer is one.

The picture below walks the first example. Each cell of the triangle is one split. Its row is `a`, its column is `b`, and the number inside is `c`.

<figure data-figure="every-split"></figure>

Ten splits are checked and one is crossed out: 2, 2, 2. That leaves 9.

This is correct, because every split has its own cell. But a million items make about 500 billion cells. That is O(n²) time and O(1) space, which is too slow. Yet almost every cell counts. The few crossed-out ones are easier to find than the rest.

## Count all splits, then remove each tie

Count the whole triangle first. With `a = 1`, `b` can be anything from 1 to `n - 2`. Each row below is one cell shorter. So the total is `(n - 2) + (n - 3) + ... + 1`, which is `(n - 1) × (n - 2) / 2`.

Now take away the splits where the top is shared. A shared top needs two people with the same count, so one number describes it. Call that number `pair`. The third person gets `n - 2 × pair`, and there are three cases:

- **The third holds more.** That person is ahead alone, so nothing is removed.
- **The third holds the same.** All three tie. This is one split, so remove 1.
- **The third holds less.** The pair shares the top. Any of the three people can be the one with less, so remove 3.

The picture below uses 9 items, which have 28 splits. Watch the third person's count fall as the pair's count grows.

<figure data-figure="remove-ties"></figure>

### Why nothing is missed

A split with three different shares always has one person ahead, so it stays. Every other split has an equal pair, and the loop meets each one. No split is removed twice, because each belongs to one value of `pair`.

The equal split is easy to forget or to treat as one more pair. On 9 items, a version that leaves it in returns 25, but the answer is 24.

### Cost

The pair holds at most `(n - 1) // 2` each, where `//` is division rounded down. Otherwise nothing is left for the third. So this is O(n) time and O(1) space.

## Count the ties without a loop

The pairs that lose three splits come one after another, so we can count them without visiting them.

- The third holds less than the pair only when the pair's count is more than a third of `n`. The smallest such count is `low = n // 3 + 1`.
- The largest is `high = (n - 1) // 2`, as before.

That makes `high - low + 1` tied counts, with three splits each. Take one more split away when `n` is a multiple of 3, for the equal one.

With 11 items there are 45 splits, `low` is 4 and `high` is 5. Two tied counts remove six splits, and the answer is 39.

### Cost

It is a fixed handful of sums for any `n`, so O(1) time and O(1) space. The product `(n - 1) × (n - 2)` reaches about a trillion. In C++ and Java it needs a 64-bit integer.
