## Try every length for the last run

Every tire slows down, and every switch costs time. We have to decide when a fresh tire is worth the wait.

Call the laps between two switches a **run**. A run stays on one tire, so a whole race is a list of runs with a switch between each two.

First, price the runs. For a run of `x` laps, add up the lap times on each tire and keep the cheapest total. The tire with the fastest first lap isn't always the cheapest for two laps. With tires `[2, 100]` and `[3, 2]`, a run of two takes 202 on the first and 9 on the second.

Next, decide how to split the race. We don't know how long the last run should be, so try every length. Each choice leaves fewer laps to finish, which is the same question again. Add a switch only when some laps come before the last run.

The picture below does this for the first example. Each line of the tree is labelled with the length of the last run. Watch for a number of laps that comes up twice.

<figure data-figure="splits"></figure>

It is correct, because every split is tried. But each extra lap doubles the work. That is O(tires + 2^numLaps) time, hopeless for 1,000 laps. The recursion goes `numLaps` deep, so it takes O(numLaps) space.

## Best run per length, then a table over laps

Two things waste time: pricing runs nobody would choose, and solving the same number of laps again. Fix each in turn.

### Stop a run when a fresh tire is cheaper

At any lap after the first of a run, we could switch to the tire with the cheapest first lap. That lap then costs `change_time` plus that first lap. So a lap dearer than this limit never belongs in a best plan. Later laps on the same tire are slower still, so the run can stop there.

The picture below prices the three tires of the third example. The switch is 2 and the cheapest first lap is 1, so the limit is 3. Each crossed-out lap ends a run.

<figure data-figure="prices"></figure>

Since `r` is at least 2, lap times at least double. The limit is at most 200,000, so no run passes 18 laps, and no number gets large enough to overflow.

### Keep the best time for each number of laps

The best time for the first 2 laps is the same however the race goes on. So keep one box for each number of laps, and fill them in order.

To fill box `i`, try every length for the last run. Add the box for the laps before it, a switch if there are any, and the price of the run. Keep the smallest total.

In the picture below, blue marks the laps before and their box. Purple marks the last run and its price. Orange marks the box being filled.

<figure data-figure="boxes"></figure>

Each box reads only boxes to its left, which are already final. Solving smaller questions once and building on them is called dynamic programming.

### Why nothing is missed

The last run has some length, and we try them all. Whatever that length is, the laps before it should take their best time, which is already in a box.

Stopping at the limit is not a rule for when to switch. A lap within the limit may still be a poor choice. With the tire `[1, 2]`, a switch of 3 and eight laps, staying on for every lap within the limit takes 23 seconds. Four runs of two laps take 21. The boxes find that, because they compare every length.

### Cost

Each tire adds at most 18 laps, so pricing takes O(tires) time. Filling the boxes tries up to `numLaps` lengths for each of `numLaps` boxes. Together that is O(tires + numLaps²) time. The prices and the boxes take O(numLaps) space.
