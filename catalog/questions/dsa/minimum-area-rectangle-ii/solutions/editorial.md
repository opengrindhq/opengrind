## Pair up diagonals by midpoint and length

The rectangle may be tilted, so its corners need not line up with anything. We can't look for matching rows and columns.

The simplest way is to test every set of four points. With 50 points that is 230,300 sets, and the count grows with the fourth power of `n`. Most of that work is wasted on points that have nothing to do with each other.

### What two diagonals tell us

Look at two points at a time instead. A rectangle has two diagonals, the lines between opposite corners. They cross at the middle of both, and they are equally long.

It works the other way round too. If two pairs of points have the same middle and the same length, that middle is equally far from all four points. So the four points are the corners of a rectangle.

The picture below draws two such pairs from the fourth example, then joins their ends.

<figure data-figure="two-diagonals"></figure>

### Find each diagonal's partner

So go through every pair of points and note its middle and its length. An earlier pair with the same two facts is its partner. Keep the pairs in a hash map, a store that finds a key at once:

- **The middle** is half of `(x1 + x2, y1 + y2)`. We keep the two sums and skip the halving, so every number stays an integer.
- **The length** stays squared, which skips the square root.

The picture below runs this on the fourth example. Watch the coloured cells. A pair that agrees only on the length, or only on the sums, is no partner. The last pair agrees on all three numbers.

<figure data-figure="match-pairs"></figure>

### The area

Write each diagonal as its change in x and in y: here `(-4, 3)` and `(0, 5)`. Their cross product is `-4 × 5 − 3 × 0 = -20`. Drop the sign, and it is always twice the rectangle's area. Half of 20 is 10.

One group can hold more than two pairs. Then every two of them make a rectangle, so a new pair is measured against each pair already in its group. The smallest area is the answer.

### Why nothing is missed

Every rectangle has exactly two diagonals, and both are pairs we visit. When the second one arrives, the first is already in the group. And two different pairs in one group can't lie on one line, since the same middle and length would make them the same pair. So every area is above 0.

Three near-misses fail:

- **Only upright rectangles.** On `[[3, 0], [4, 2], [1, 1], [2, 3]]`, a search for sides along the axes returns 0. The turned square has area 5.
- **Only the middle.** On `[[0, 3], [4, 3], [2, 6], [2, 0]]`, the two lines cross at one middle but are 4 and 6 long. Matching the middle alone returns 12. The answer is 0.
- **32-bit numbers.** With coordinates up to 40000, each product in the cross product can reach 1.6 billion, and their difference 3.2 billion. That is more than a 32-bit integer holds, so use 64 bits.

### Cost

There are about `n²/2` pairs. Pairs in one group share a middle, so no two of them share a point, and a group holds at most `n/2`. Measuring a pair against its whole group makes O(n³) time in the worst case. Most inputs have small groups and run close to O(n²). The hash map keeps every pair, so it takes O(n²) space.
