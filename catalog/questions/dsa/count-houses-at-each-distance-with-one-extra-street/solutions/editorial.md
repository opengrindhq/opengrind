## Walk out from every house

On a plain row, the distance between two houses is the gap between their numbers. The extra street is a shortcut, and it helps some pairs but not others.

The simplest way is to let a walk find out. Start at one house and visit its neighbours, then their neighbours, and so on. This is a breadth-first search, and it reaches every house by a shortest route. Add one to the count for each distance it finds, then do the same from every other house.

The picture below walks the first example: four houses, with the extra street joining 1 and 3. Each step fills one row of the grid of distances.

<figure data-figure="every-walk"></figure>

It is correct, and it counts both orders by itself. Each walk costs O(n), so `n` walks cost O(n²) time, with O(n) space. For 100,000 houses that is 10 billion distances, which is too slow.

But look at the last two rows, up to column 3. Every way out of house 4 starts with the street to house 3. So its row is the row above plus one. The grid is full of numbers we can work out without walking.

## Count the ring and the two tails

The houses from `x` to `y`, closed by the extra street, form a ring. The other houses hang off it in two tails. Each tail meets the ring at one house, its end. The pictures from here on use nine houses, with the extra street joining 3 and 6.

Every pair belongs to one of four groups. We count each pair once, and double at the end.

**Two ring houses.** From a ring house you can go round either way. So two others are `gap` streets away, or only one when `gap` is exactly half the ring.

<figure data-figure="round-the-ring"></figure>

**A tail with its own end.** These houses are just a plain row. A tail of `size` houses has one house at each distance from 1 to `size` from its end. Two of its own houses are `d` apart in `size - d` ways.

**A tail house and another ring house.** The way in always goes through the tail's end. A tail house `d` streets from the end is `d + t` from a ring house `t` streets round. As `d` goes 1, 2, 3, the distance goes up by one each time. So the whole tail fills a run of distances, from `t + 1` to `t + size`, with no gaps.

A run needs only two changes: add where it starts, take off just after it ends. A running total then gives the count at every distance. Those changes are kept in a list called a difference array.

Watch the two orange changes in each step below, however long the tail is.

<figure data-figure="tail-to-ring"></figure>

**One house in each tail.** The short way crosses the extra street. A left house `d` streets before the ring is `d + 1 + e` from a right house `e` streets after it. That is one more run for each left house.

<figure data-figure="tail-to-tail"></figure>

### Why it is correct

Every pair of different houses falls in exactly one group, and each group uses the shortest way. A tail has only one way in, so its houses can't avoid the end.

One case has no ring. When `x` and `y` are the same house, the extra street is useless. The crossing would still add a street nobody walks. On `n = 5, x = 3, y = 3`, house 2 to house 4 would be counted at distance 3 instead of 2. So that case returns the plain row's counts, `2 × (n - k)`.

### Cost

The ring has at most `n / 2` distances, and each costs constant work. Each run costs two changes. There are at most `n / 2` runs for each tail, and one for each house of the left tail. Three running totals, each over `n` distances, finish the job. That is O(n) time. The lists of counts and changes take O(n) space.
