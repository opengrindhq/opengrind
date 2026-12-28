## Best earnings at each point

A passenger the taxi takes can block others. A long ride may pay well, yet cover two short rides that pay more together.

The simplest way is to try every set of rides that don't overlap. Each ride can be in or out, so every new ride doubles the number of sets. Just 30 rides make about a billion, and there can be 30,000.

A tempting shortcut is to take the ride that pays most, then the next one that still fits. The picture below runs that rule on three rides.

<figure data-figure="richest"></figure>

So we can't pick by pay alone. We need to compare totals.

### Look at the last thing the taxi did

Suppose the taxi has reached the last point. Either somebody gets off there, or nobody does. The picture below shows every way to finish on the fourth example.

<figure data-figure="last-ride"></figure>

In each way, everything before is the same smaller question: what is the most money by an earlier point? That question doesn't depend on which rides were taken, only on the point. So we answer it once for each point and write it down.

### Fill one box for each point

Let `best[p]` be the most money the taxi can have by point `p`. A ride pays when it ends. There are two kinds of choice at each point:

- **Nobody gets off.** The total is `best[p - 1]`, the box before.
- **A ride from `start` ends here.** The total is `best[start]` plus what the ride pays, `end - start + tip`.

Keep the largest. To find the rides that end at a point quickly, group them by end point first.

The picture below fills the boxes for the fourth example. Watch the arrows: each one starts at a box that is already final.

<figure data-figure="walk"></figure>

At point 6 the ride from 4 loses, so the box keeps 7. That 7 is then what the ride from 6 to 8 builds on. The best plan carries 2 to 5, drives empty from point 5 to point 6, and carries 6 to 8, for 7 + 6 = 13.

Building each answer from smaller answers we kept is called dynamic programming.

### Why nothing is missed

The best plan by point `p` either ends with a ride that gets off at `p`, or has no such ride. If it has none, all its money was made by point `p - 1`. If it has one, its other rides were all over by that ride's `start`, so they made at most `best[start]`. We compare all of these, and the taxi never drives back, so a filled box never changes.

### The trap: adding to the wrong box

A ride's pay goes on top of the box at its pickup point, not the box at its drop-off. The drop-off box may count money made while this passenger was in the car. On the first example, that mistake returns 17, but the answer is 9.

### Cost

With `n` points and `m` rides, each point is visited once and each ride is looked at once. That is O(n + m) time. The boxes and the grouped rides take O(n + m) space. The total can reach 3 billion, so C++ and Java need a 64-bit integer.
