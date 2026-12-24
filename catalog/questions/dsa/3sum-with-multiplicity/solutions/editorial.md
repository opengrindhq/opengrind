## Try every triple

The answer can run into billions, so even counting the triples one at a time takes too long. But one at a time is the simplest place to start.

Pick three positions `i < j < k`, add their values and compare the sum with the target. Count the hits. At the end, take the remainder modulo 10^9 + 7.

The picture below walks the second example, `arr = [4, 0, 4, 0, 4]` with target 4. The grid has a cell for every index triple. Watch the values in the green cells.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But 3,000 numbers make about 4.5 billion triples. That is O(n³) time and O(1) space, far too slow.

All three hits added the same values: 0, 0 and 4. We did one sum three times.

## Count each value and combine the counts

Any 0 can stand in for any other 0. So positions don't matter, only how many copies of each value there are. Choose three values that make the target, then work out how many index triples have those values.

When the three values differ, that is a product. With 2 copies of `a`, 3 of `b` and 5 of `c`, there are 2 × 3 × 5 = 30 index triples.

### When values are equal

A plain product goes wrong when a value is used twice. The picture below shows why, on the two 0s of the second example.

<figure data-figure="equal-pair"></figure>

The product counts a position paired with itself, and it counts every real pair twice. So a value with `copies` copies gives `copies × (copies - 1) / 2` pairs.

Using one value three times works the same way. The picture below picks three of the four 100s in the third example.

<figure data-figure="equal-three"></figure>

That gives `copies × (copies - 1) × (copies - 2) / 6`.

### Going over the values

Values run from 0 to 100, so there are few choices to try. First count the copies of each value. Then loop over `a` and `b`, which fixes `c = target - a - b`. Keep only `a <= b <= c`, so each choice of values comes up once.

Each choice falls in one of four cases:

- **All three equal:** pick three of the copies.
- **Only `a` and `b` equal:** pairs of `a` times copies of `c`.
- **Only `b` and `c` equal:** copies of `a` times pairs of `b`.
- **All different:** multiply the three numbers of copies.

The picture below runs this on the second example. Watch the grid: crossing out cells where `c` is below `b` leaves four choices.

<figure data-figure="by-value"></figure>

### Why nothing is missed

Take any index triple that hits the target and put its values in rising order. That is one choice of `a <= b <= c`, so it is counted in that cell and no other.

Two mistakes are common. Always multiplying the copies gives 27 on `arr = [2, 2, 2, 5]` with target 6, but the answer is 1. Forgetting the remainder fails on 3,000 copies of 100 with target 300, where the count is about 4.5 billion.

### Cost

Counting the copies is one pass over the array. After that there are 5,151 choices of `a` and `b`, however long the array is. So this is O(n) time. The copies take 101 slots, which is O(1) space.
