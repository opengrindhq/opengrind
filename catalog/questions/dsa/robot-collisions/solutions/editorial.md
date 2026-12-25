## Resolve the closest approaching pair, again and again

One robot can collide many times, and its health changes each time. So we need to know who meets whom, and in what order.

Two robots meet only if the left one moves right and the right one moves left. They must also be neighbours, with nobody left between them.

All robots move at one speed. So among the neighbours that face each other, the closest two meet first. That gives a direct way to play it out:

1. Put the robots in order along the line.
2. Read the whole line and find the closest two neighbours facing each other.
3. Play out their collision, then read the line again.
4. Stop when no two neighbours face each other.

The picture below runs this on the third example. The robots at 7 and 8 are far along the line, but they meet first.

<figure data-figure="closest-pair"></figure>

This is correct, because it follows the collisions in the order they happen. But each collision costs a read of the whole line. With 100,000 robots there can be 50,000 collisions or more, and billions of reads. That is O(n²) time and O(n) space.

## Sort by position and fight with a stack

Do we need to follow the clock? Take one robot that moves left. The right-movers on its left stand in its way, and it must get past the nearest before it can reach the next. So who it meets depends on their order along the line, not on the time.

So walk the line from left to right, and keep the right-movers still in play in a pile, the nearest on top.

- **A right-mover** goes on top of the pile. Only a left-mover further along can meet it.
- **A left-mover** meets the top of the pile. If it wins, the top comes off, and it meets the next one with one health less. It stops when it is removed or the pile is empty.

The picture below runs this on the same example. Watch the robot at 5. It beats the robot at 3, but drops from 8 to 7. That one lost health decides its next collision.

<figure data-figure="waiting-pile"></figure>

A pile where you add and remove only at the top is called a stack.

### Why the order is safe

This walk plays out the robot at 5 before the one at 8, though 7 and 8 met first in time. That changes nothing. Each left-mover still meets the right-movers nearest first. Each right-mover still meets the left-movers nearest first, because the walk reaches them in that order. So every robot has the same collisions, in the same order, as on the real line.

### Three easy mistakes

**Walking the list, not the line.** The robots come in no particular order. The picture below takes them as listed, with the first at 5 moving right and the second at 1 moving left. They move apart, but this version makes them collide.

<figure data-figure="list-order"></figure>

**Letting the winner keep its health.** With healths 7 and 3, the winner ends on 6, not 7.

**Returning the healths in line order.** The answer follows the order given. So keep each robot's index when you sort, and store its health under that index. On the second example, line order gives `[9, 4]`, but the answer is `[4, 9]`.

### Cost

Sorting takes O(n log n) time. After that, every collision removes at least one robot, so there are fewer than `n` collisions in the whole walk. The walk is O(n), and the sort decides the total: O(n log n) time.

The healths, the sorted order and the stack each hold at most `n` items, so the space is O(n).
