## Count the groups again after each road

One road can turn two good groups into one, or a good group into a bad one. The answer after each road depends on every group at that moment, not only on the road.

The simplest way is to give every city a label for its group. When a road joins two groups, rename one label. Then count the cities under each label, and count the even and odd groups among them.

The picture below runs this on the fourth example. Watch the grid: every road fills a whole new row, even when few labels changed.

<figure data-figure="recount"></figure>

It is correct, because the labels always say which cities are together. But with 100,000 cities, each road reads 100,000 labels. That is about 10 billion reads in all: O(n²) time and O(n) space, which is too slow.

## Track group sizes and two counters

Look at the last road in that picture. It joined cities 5 and 6, and we still read the other five cities.

**A road can change only the two groups it joins.** Every other group keeps its size. So keep two counters, one for even groups and one for odd groups, and correct them instead of starting again. When a road joins two different groups:

1. Take each old group out of its counter, if it has at least two cities.
2. Add the two sizes, and put the new group in the counter for that size.

A city alone was never in a counter, so there is nothing to take out for it. If both cities are already in one group, the counters stay as they are.

### Finding a group and its size

We need the two groups quickly. Give every city a **parent**. A city that is its own parent is a **root**: it stands for its group and holds its size. To find a city's group, follow parents up to the root. To merge two groups, put the smaller root under the larger and add the sizes.

The picture below steps through the same roads. At each road, compare the two counters before and after, and see which sizes made them move.

<figure data-figure="counters"></figure>

This is called **union-find**, or disjoint set union.

### Why it's correct

Before each road, the counters hold exactly the groups of at least two cities. The road replaces at most two groups with one. We take out the old ones and add the new one, so the counters are right again.

Starting the odd counter at `n`, as if lone cities were bad groups, breaks this. On three cities with roads 0–1 and 0–2, it gives 0 after the first road. The answer is 1.

The check for equal roots matters too. In the second example, road 1–3 joins two cities of the same group of three. Merging that group with itself would record a size of 6.

### Cost

Two habits keep the climbs short. The smaller group goes under the larger, and each climb points cities at their grandparents on the way. Together they make a climb take a nearly constant number of steps on average, written `α(n)`. The counters add a fixed amount of work per road.

So the time is O(n α(n)). The parents and sizes take O(n) space.
