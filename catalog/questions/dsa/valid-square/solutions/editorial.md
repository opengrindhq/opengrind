## Sort the six distances

The points come in no order, so we don't know which ones are neighbours. The square may also be tilted, so its corners need not line up with the axes.

We could try the points in every order and test the angles each time. That means more cases and more ways to slip. There is a check that needs no order at all.

### Measure every pair

Four points make only six pairs. In a square, four of those pairs are sides, and the other two are the diagonals. So measure all six, and see whether the lengths fit.

For two points, take the difference in `x` and the difference in `y`. The square of the distance is `dx * dx + dy * dy`. Stop there, without a square root. The numbers stay integers, so comparing them is exact.

The picture below measures the six pairs of the fourth example. Watch the short pairs go round the outside, and the long ones cross the middle.

<figure data-figure="six-pairs"></figure>

### Check the lengths in order

A square's diagonal is longer than its side. So sort the six squared lengths, and the sides come first. Two things must then hold:

1. The first four are equal, and above zero.
2. The last two are both twice the first.

The "twice" comes from a right angle. Two sides and a diagonal make a triangle. When the corner between the sides is a right angle, the squared sides add up to the squared diagonal. The sides are equal, so that sum is twice one of them.

<figure data-figure="check-lengths"></figure>

### Why the diagonals matter

Four equal sides are not enough. Push a square sideways and it leans, but its sides keep their length. That shape is a rhombus. The picture below runs the same check on one, the test `leaning-rhombus`.

<figure data-figure="rhombus"></figure>

One diagonal got shorter and the other longer. A check that stops after the four sides would call this a square.

### Why it's correct

Every square passes, as we saw. The other way round, suppose four points pass. The two longest pairs can't share a point: no four points on a plane have lengths that fit that way. So the four equal pairs go round the outside, and make four equal sides. Each corner then has two sides whose squares add up to the squared diagonal across it. That happens only at a right angle, so the shape is a square.

The "above zero" part matters too. In the test `all-same-point`, all four points sit on one spot. Every length is 0, and 0 is twice 0, so the rest of the check would pass.

### Cost

There are always six pairs to measure and six numbers to sort. The work never grows, so this is O(1) time and O(1) space.

The largest squared length is 20,000² + 20,000² = 800,000,000. Twice that is still under the 32-bit limit, about 2.1 billion. With larger coordinates, use 64-bit integers.
