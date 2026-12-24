## Pick the best type each time

One type has many boxes with little in them. Another has a few boxes with a lot. Which should go on the truck?

Think of the truck as a row of places. Every box takes one place, whatever it holds. So the number of boxes in a type doesn't make it good. Only the units in one box do. Each place should hold the fullest box we can still get.

So look over the types not used yet and find the one with the most units per box. Load as many of its boxes as fit. Then look again, until the truck is full or the types run out.

The picture below runs this on the fourth example. Each cell is one box, and shows the units it holds. Watch the table at the bottom too: every round looks at the types again.

<figure data-figure="pick-best"></figure>

The answer is right, but the looking repeats. With `k` types there can be `k` rounds, and each scans up to `k` types. That is O(k²) time. For 1,000 types it is about 500,000 looks. The list of unused types takes O(k) space.

## Sort by units per box

The units in a box never change, so there is no need to search for the best type again and again. Sort the types by units per box once, highest first. Then the next type in line is always the best one left.

Walk the sorted types. Load every box of a type while they all fit. When they don't, load as many as there are free places. The truck is then full, so stop.

The picture below shows the same boxes after the sort. Watch how the walk only goes down, and never reaches the last row.

<figure data-figure="sorted-load"></figure>

Taking the best choice in front of you, and never going back on it, is called a greedy algorithm.

### Why nothing better is missed

When the truck is full, no box left behind holds more than any box on the truck. Any other full load trades some boxes on the truck for boxes left behind. Each trade brings in a box with the same units or fewer, so the total can't grow. Leaving a place empty can't help either, because every box holds at least one unit.

If every box fits, we load them all, and nothing can beat that.

This works because every box takes the same room. If boxes also had different weights and the truck a weight limit, the fullest box could use up too much of it.

### The order that looks right

Starting with the type that has the most boxes is the tempting mistake. The picture below runs it on the same boxes. The longest row goes in first and takes most of the places.

<figure data-figure="most-boxes"></figure>

The test `most-boxes-trap` catches it too: that order gives 3, and the answer is 7. Loading in the order of the input fails on `input-order-trap`, where the best type is listed last.

### Cost

Sorting takes O(k log k) time, and the walk looks at each type at most once. The sorted copy takes O(k) space. The size of the truck doesn't matter, because a whole type is loaded in one step.
