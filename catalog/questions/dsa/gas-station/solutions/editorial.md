## Drive the circle from every start

A stop can cover its own leg and still be a bad start. The car may run dry several legs later, so one stop's numbers don't settle anything.

The simplest way is to try them all. From each stop, drive the lap with an empty tank. Add the fuel, take off the cost, and give up as soon as the tank falls below 0. The first start that finishes the lap is the answer.

The picture below does this for `gas = [5, 3, 1, 6, 2]` and `cost = [3, 2, 5, 3, 3]`. Each row is one start.

<figure data-figure="every-start"></figure>

It is correct, because no start is skipped. But a car may drive almost the whole circle before it fails. With 100,000 stops that can be about 5 billion legs: O(n²) time, with O(1) space.

Now look down the column of stop 2 in the grid. The first three cars all ran dry there. Did we need to drive all three?

## One pass, resetting the start when the tank runs dry

Take the car from stop 0. It reached stop 1 with 2 units left, then ran dry after stop 2. A car that starts at stop 1 begins with 0 units, which is less. So it must run dry by the same leg.

This holds for every stop the first car passed, because it arrived at each one with 0 or more. One failure rules out every start in the stretch. The next candidate is the stop after the failing leg.

The picture below makes one pass over the same stops. Watch stop 2, where one failure crosses out three rows.

<figure data-figure="walk"></figure>

This is a greedy method: it keeps one candidate and never goes back. It drove 5 legs where the first approach drove 11.

### Why the candidate gets round

The pass never drives the candidate through the stops before it. Those legs need a reason too.

The picture below draws the total of fuel minus cost, never reset. Every reset happens at a new lowest point of that line.

<figure data-figure="low-point"></figure>

So the candidate starts at the lowest point, and up to the last stop it never falls below 0. Then it drives the early stops with the same ups and downs. Its lowest moment there is the end of the lap, when it holds exactly `total`. If `total` is 0 or more, it gets round.

Every smaller index was ruled out, so this is also the smallest answer.

### When the circle is short of fuel

Leaving out the check on `total` is the common mistake. On `gas = [2, 0, 2, 0]` and `cost = [1, 2, 1, 1]` it returns 2, but the answer is -1. The picture below walks that circle.

<figure data-figure="short"></figure>

The tank never fell below 0 after the reset. Only the total remembers the unit lost before it.

The same check covers a pass that runs dry at the last stop. Then `start` points past the end. But every stretch lost fuel, so `total` is below 0 and the answer is -1.

### Cost

Each stop is visited once, with a few additions, so this is O(n) time. Only `tank`, `total` and `start` are kept, so it is O(1) space.
