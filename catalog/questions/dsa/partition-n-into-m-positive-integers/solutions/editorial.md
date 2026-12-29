## Build every order, then drop repeats

Finding `m` numbers that add up to `n` is easy. The hard part is listing each set of parts only once. A search picks one part at a time, so it picks them in some order, and 1 + 2 + 3 has six orders.

The simplest search tries every part that leaves at least 1 for each later one. The last part gets no choice: it takes all that is left. To drop repeats, sort each finished list and keep it in a set.

The picture below splits 6 into 3 parts. The row is the first part, the column is the second, and the number in a cell is the third. A green cell is a new way. An orange one was already in the set.

<figure data-figure="orders"></figure>

It is correct, because every order is built and the set drops the repeats. But ten orders gave only three ways, and the gap grows fast. Splitting 40 into 12 parts has 3,036 ways and about 1.7 billion orders.

The number of orders is C(n − 1, m − 1): line up `n` units and choose `m − 1` of the `n − 1` gaps to cut. Sorting each list makes the time O(m log m · C(n − 1, m − 1)). The set holds every way, so the space is O(m · ways).

## Choose parts in order

Any set of parts has exactly one order from small to large. So build only that order: the next part is never smaller than the last one. Then no way can come out twice.

That rule also limits how big a part can be. The next part is the smallest of all the parts still to come. So that many parts of its size must fit in what is left. The picture below tries first parts of 1, 2 and 3 for a total of 6.

<figure data-figure="even-share"></figure>

A first part of 3 needs at least 9. So the next part is at most an even share: what is left, divided by the parts left, rounded down.

The picture below fills the same grid again. Watch the brace, which covers the sizes the next part may have. Each time it is worked out, the cells outside it are crossed out without being built.

<figure data-figure="in-order"></figure>

After each call returns, the code takes its part off the list and tries the next size. Take a part, go deeper, take it back: this is called backtracking.

### Why nothing is missed or repeated

Take any way and sort its parts. Each part is at least the one before. Each is also at most the even share, since the parts after it are no smaller. So the search walks that path and finds the way. Any other order gets smaller somewhere, and the rule stops it there.

### Near-misses

- Passing `p + 1` to the next call forbids equal parts. For `n = 2, m = 2` it returns nothing, but the answer is 1 + 1.
- Stopping one below the even share fails on the same input. The share is 1, and 1 is the part we need.
- Keeping the first cap, `n / m`, for every part is too strict. For `n = 5, m = 2` it stops at 2, so it never picks the 4 in 1 + 4.

### Cost

While two or more parts are still to pick, no call is wasted: taking the smallest allowed part again and again always leaves a valid last part. So those calls number at most `m` for each way. The last part tries up to `n` sizes, and only one leaves nothing. Since `m` is at most `n`, the time is O(n · ways).

The calls go `m` deep, and the shared list holds at most `m` parts. So the extra space is O(m), not counting the answer.
