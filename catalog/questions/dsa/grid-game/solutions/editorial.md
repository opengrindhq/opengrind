## Try every pair of routes

The first robot doesn't play for its own points. It plays to leave little behind, so we must know what the second robot could do after each choice.

A robot can't move up, so it goes down exactly once. The column where it turns down fixes its whole route. With `n` columns, each robot has `n` routes.

The simplest way is to try every pair. Fix the first robot's turn and set its cells to 0. Then add up every route of the second robot and keep the largest. Do this for each first turn, and return the smallest of those largest totals.

The picture below runs this on the first example. Each row of the lower grid is one first route.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But there are n² pairs, and adding up one route reads about `n` cells. That is O(n³) time. The two copied rows take O(n) space.

## One sweep for each first route

Neighbouring routes of the second robot are almost the same. When its turn moves one column right, the route gains one top cell and loses one bottom cell.

So keep two numbers: the top points up to the turn, and the bottom points from the turn on. Their sum is the route's total. The picture below fills the same grid of pairs this way.

<figure data-figure="one-sweep"></figure>

Each total now takes constant work, so the time is O(n²). The space is still O(n). For 50,000 columns that is 2.5 billion pairs, still too slow.

## Compare the two leftover totals at each turn

We don't need to try the second robot's routes at all. The first robot leaves only two pieces: the top row right of its turn, and the bottom row left of it. The picture below shows them on the fourth example.

<figure data-figure="two-pieces"></figure>

The top piece lies wholly to the right of the bottom piece. To touch the bottom piece, the second robot must go down before the first robot's turn. It then can't come back up for the top piece. So it gets one piece, and it can take all of it. It picks the larger.

Now move the first robot's turn one column right. The top piece loses one cell and the bottom piece gains one. Two running totals follow that, in constant work. Running totals along a row like these are called prefix sums.

In the picture below, watch the two totals cross. Turning early leaves too much on top, and turning late leaves too much below.

<figure data-figure="two-totals"></figure>

### Why nothing is missed

Every first route has one turn, and the pass weighs every turn. At each one, the larger piece is exactly what the second robot gets. So the smallest of those is the answer.

Two slips are common:

- **Taking the most points for the first robot.** On `grid = [[4, 1, 3], [2, 6, 5]]`, its richest route turns at column 0 and leaves 4. Turning at column 1 leaves only 3.
- **Counting the bottom cell under the turn.** The first robot takes that cell too. So compare the two totals first, and add the cell after.

### Cost

One pass adds up the top row and one weighs the turns, so this is O(n) time. Only a few numbers are stored, so it is O(1) extra space. A row can add up to 5 billion, so the totals need 64-bit integers.
