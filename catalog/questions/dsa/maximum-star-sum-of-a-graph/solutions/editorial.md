## Measure every star

A star can sit at any node, and it can take any few of that node's neighbours. We don't know which centre is best, or which neighbours it should take.

The simplest way is to measure every star. Visit each node as the centre. Start with the star that takes nobody. Then go through the neighbours, and add each one to every star that still has an edge left. Keep the largest sum.

The picture below walks the fourth example, one centre at a time, with `k = 2`. Watch the list at centre 1: three neighbours already make seven stars.

<figure data-figure="every-choice"></figure>

It is correct, because every star has one centre, and we list every star there. But the list can double with each neighbour. A centre with 30 neighbours can have about a billion stars, which is far too slow.

The time and the space both grow with the number of stars. That is up to `2^d` at a centre with `d` neighbours.

## Top k positive neighbours at each node

Look again at the list for centre 1. Taking the neighbour worth 9 adds exactly 9, whatever else the star takes. So we can judge each neighbour by its value alone.

That settles which ones to take. A positive neighbour raises the sum, and a negative one lowers it. When there are more positive neighbours than edges, the largest ones raise it most.

So for each centre, keep the positive neighbour values and sort them from largest to smallest. Add the first `k` to the centre's own value, or all of them if there are fewer. Taking the best item at each pick like this is called a greedy choice.

The picture below runs this on the same graph. Watch what is crossed out. At centre 1 a positive value is left because both edges are used. At centre 3 an edge is left because the last value is negative.

<figure data-figure="best-neighbours"></figure>

### Why it's correct

Take any star at this centre. Dropping a negative neighbour raises its sum. Swapping a smaller neighbour for a larger one that was left out raises it too. A spare edge and an unused positive neighbour mean we can add more. When none of these moves is possible, the star has the sum we computed. And since every node gets a turn as the centre, the best star overall is found.

The trap is filling all `k` edges. The picture below does that on `vals = [5, -1, -2]` with `k = 2`, where node 0 is joined to both others.

<figure data-figure="forced"></figure>

Two smaller mistakes give wrong answers too. Each edge must be stored at both of its ends, because either end can be the centre. And the best sum can't start at 0: when every value is negative, the answer is negative.

### Cost

Let `n` be the number of nodes and `m` the number of edges. Each edge adds one value to each of two lists, so the lists hold `2m` values. Sorting them all takes at most O(m log m) time, and visiting the nodes takes O(n). That is O(n + m log m) time in total. The lists take O(n + m) space.
