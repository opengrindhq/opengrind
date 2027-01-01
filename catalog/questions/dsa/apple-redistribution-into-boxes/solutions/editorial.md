## Try every group of boxes

There are many ways to choose boxes, and it isn't clear which choice uses the fewest.

One worry goes away at once. A pack may be split, so it never matters which apple goes where. Put all the apples in one line. A group of boxes works when its capacities add up to at least that many apples.

The simplest way is to try every group: each single box, then each pair, then each three. The first group with enough room is the answer, because every smaller group has already failed.

The picture below does this on the second example, with 12 apples and boxes of 4, 2, 6 and 1. Each cell of the grid is one group, and its number is the room in that group.

<figure data-figure="every-group"></figure>

It takes 11 tries to reach the answer, 3. That is fine for four boxes. But `m` boxes make about `2^m` groups, and adding up each one takes up to `m` steps. So this is O(m · 2^m) time and O(m) space. With 50 boxes it would never finish.

## Largest boxes first

Look at the grid again, one row at a time. The best single box holds 6. The best pair holds 10, and it is the two largest boxes, 6 and 4.

That is true of every row. Swap any box in a group for a larger one outside it, and the group holds more. So no group of `k` boxes holds more than the `k` largest.

One try per row is then enough. If the `k` largest boxes can't hold the apples, no other group of `k` can.

So sort the boxes from largest to smallest. Take them in that order, adding up their room, and stop once it reaches the number of apples.

The picture below runs this on the same example. Watch the grid: each box taken writes one number and crosses out the rest of that row.

<figure data-figure="fill"></figure>

Three groups are measured here, where the first approach needed 11. Taking the best choice at each step and never undoing it is called a greedy algorithm.

### Why it is the fewest

Say we stop after `count` boxes. One box earlier, we held the `count - 1` largest, and they were too small. Every other group of `count - 1` holds no more than that, so none of them works either. Smaller groups hold even less.

Two slips break this:

- Taking the smallest boxes first. With 10 apples and boxes of 1, 1 and 10, that uses 3 boxes. The box of 10 is enough alone.
- Stopping only when the room is more than the apples. In the picture, the room reaches exactly 12 for 12 apples. Equal is enough, and a fourth box would be one too many.

### Cost

Adding up the packs takes O(n). Sorting the boxes takes O(m log m), and the walk over them O(m). That is O(n + m log m) time. The sorted copy of the boxes takes O(m) space.
