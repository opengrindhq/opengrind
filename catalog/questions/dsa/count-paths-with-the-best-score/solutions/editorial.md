The hard part is that the question asks for two things at once. We need the highest score, and we need to count only the routes that collect it. A big digit nearby doesn't help if it leads to a poor route, or if no route can step on it.

## Walk every route from S to E

The direct way is to walk every route. From each cell, try up, left and the diagonal, and carry the score along. When a route reaches `E`, compare its score with the best so far. A higher score becomes the new best, with a count of one. An equal score adds one to the count.

The picture below does this on the first example. Each step finishes one more route.

<figure data-figure="every-route"></figure>

This is correct, because every route is walked. But each cell offers up to three moves, and a route can take `2n - 2` of them. That is O(3^(2n)) time at worst. The space is O(n), for the route being walked. A board of 100 rows would never finish.

The blue boxes show the waste. Two routes came to the same cell, one with 3 and one with 2. Both were walked on, although the same moves follow both.

## Fill the board from S, keeping best score and count

What a route can collect after a cell doesn't depend on how it got there. So a route that arrives at a cell with a lower score can never catch up with one that arrives with a higher score. We can forget it.

That leaves two numbers for each cell: the best score of any route from `S` to it, and how many routes have that score.

A route enters a cell from below, from the right, or from the diagonal below right. So we get a cell's two numbers from those three:

1. Take the highest score of the three, and add the cell's own digit.
2. Add up the route counts of every one that has that highest score.

The score `-1` means no route gets to a cell. It can't be `0`, because `S` itself has a real score of 0.

Go from the bottom right, right to left, then up a row. The three cells are then always finished first. The picture below uses the fourth example, which has more ties. Watch the blue cells: they bring the highest score, and only their routes are added.

<figure data-figure="fill"></figure>

Filling a grid of smaller answers in order like this is called dynamic programming.

### Why nothing is missed

Every route into a cell makes its last move from one of the three cells. Each of those already holds its true best score and count. Two routes with different last moves are different routes, so adding the counts never counts one twice.

The easy slip is to add one for each tied cell, instead of adding its routes. In the fourth example, `E` has two tied cells. One of them has two routes behind it, so the answer is 3, not 2.

The other slip is to return the score of `E` without checking it. In the third example no route gets there, so its score is still `-1`, and the answer must be `[0, 0]`.

### Cost

Each of the `n²` cells looks at three others, so the time is O(n²). The two grids take O(n²) space. The count can be huge, so take it modulo `10^9 + 7` at every cell. The score never needs that: a route steps on fewer than `2n` digits, each at most 9.
