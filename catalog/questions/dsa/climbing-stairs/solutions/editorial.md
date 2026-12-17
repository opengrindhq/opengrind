## Recurse from the top

Writing the routes out by hand works for a short staircase. At 45 steps there are 1,836,311,903 of them. We need to count routes without listing them.

Look at the end of a route, not the start. The last move onto the top is either a single step or a double step. The picture below takes all five routes to step 4 and sorts them by that last move.

<figure data-figure="last-move"></figure>

Take the last move away, and what is left is a route to a lower step. So the routes to step `n` are the routes to step `n - 1` plus the routes to step `n - 2`. Every route has exactly one last move, so none is missed and none is counted twice.

So a function can call itself once for each last move, and add what comes back. It stops at the bottom, where the counts are known. The ground, step 0, has one route, which is to stay put. Step 1 also has one, a single step.

Step through the picture below. Each line is a last move, `+1` or `+2`, into the step above it. The purple step is adding up its routes, and the blue one is where they come from. Watch for the two orange boxes: step 2 is counted twice, from the ground each time.

<figure data-figure="calls"></figure>

The answer is right, but it is built by adding up ones from the bottom of the tree. More routes means more ones. Step 45 takes over 3 billion calls.

Each call makes up to two more, and the tree is `n` levels deep. That is O(2^n) time. The calls waiting on each other take O(n) space.

## Keep two counts

A step has the same number of routes every time we ask. So count each step once, starting from the ground, where the counts are already known.

Each new count needs only the two just below it. We keep those two numbers: `ways` for the latest step, and `before` for the one below it. Their sum is the next count. Then both move up one step.

The picture below climbs the same four steps this way. One step adds the two counts, and the next moves both names up. Watch the two arrows: they are the two last moves again. The tree counted step 2 twice, and here it is counted once. A crossed-out box is a count no later step will read.

<figure data-figure="two-counts"></figure>

Building each answer from smaller answers already worked out is called dynamic programming. Here the whole table shrinks to two numbers.

### Why it's correct

When the loop reaches a step, both counts below it are final. Adding them covers both last moves, so the new count is final too. That carries on up to the top.

The start is where it goes wrong. Step 2 has two routes: two single steps, or one double step. Giving it one route because it is "one double step" fails on `n = 2`. Starting from the ground and step 1 avoids the special case, since 1 + 1 = 2.

Return the count as it is. Some counting questions ask for a remainder, but this one doesn't. The largest answer, at `n = 45`, still fits in a signed 32-bit integer.

### Cost

The loop does one addition for each step from 2 to `n`, so it takes O(n) time. It keeps two counts however tall the staircase is, so it uses O(1) space.
