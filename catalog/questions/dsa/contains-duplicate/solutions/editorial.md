## Compare every pair

A repeat can sit anywhere. The two equal values may be side by side, or at opposite ends of the list.

The simplest way is to compare every value with every value after it. The first equal pair means the answer is `true`. If no pair is equal, it is `false`.

The picture below walks the first example, `nums = [7, 3, 9, 3, 1]`. The grid beside the list has a cell for every pair: the row is the earlier value, the column the later one. Each step checks one pair. A pair that differs is crossed out, and the equal pair turns green.

<figure data-figure="every-pair"></figure>

It is correct, because every pair is checked before the answer is `false`. But each check settles only one cell. With 100,000 values there are about five billion pairs, so this is O(n²) time and O(1) space. We need a way to settle many pairs at once.

## Sort, then check neighbours

Sort a copy of the list. Equal values then sit next to each other, so only neighbouring values need a check.

Why is one check per value enough? Take a value in the sorted copy and the value just before it. If they differ, the one before is smaller, and every value before that is no bigger. So none of them can equal this value: one check rules out its whole column of pairs.

The picture below walks the third example, `nums = [12, -12, 12, 0]`. Its two 12s land on the last pair of the sorted copy. Watch the grid: each check that finds two different values crosses out a whole column.

<figure data-figure="sorted-neighbours"></figure>

The loop must reach the last pair. A loop that stops one pair early returns `false` on `[1, 2, 3, 3]`, and the test `duplicate-at-end` catches it.

Sorting takes O(n log n) time, and the walk after it O(n). The sorted copy takes O(n) space.

## One pass with a hash set

A repeat is a value you have already passed. So keep every value you pass, and ask one question of each new one: did it come by earlier?

A set answers that in one lookup, on average, however much it holds. Walk the list once. For each value:

1. If it is in the set, return `true`.
2. If not, add it to the set and move on.

If the walk ends, every value was different: return `false`.

The picture below runs this on the first example again. Watch the grid: a lookup that finds nothing crosses out a whole column, every pair of this value with an earlier one. When the second 3 asks, the first 3 is already in the set.

<figure data-figure="seen-set"></figure>

A set that finds a value by its hash, a number worked out from the value, is called a hash set.

### Why nothing is missed

Every pair has an earlier value and a later one. By the time the later one asks, the earlier one is in the set. So each pair is settled in the later value's column.

The order matters: look up first, then add. A value added before it asks finds itself, so even `[42]` looks like a repeat. The test `single` catches it.

The set must hold the values themselves. A set of sizes, with the sign dropped, takes 5 and -5 for a repeat. The test `opposite-signs` catches it.

### Cost

Each value is looked up once and added at most once. A lookup takes constant time on average, so this is O(n) time. The set can hold every value, so it is O(n) space.
