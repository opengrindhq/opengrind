## Combine chains two at a time, in rounds

Every chain is sorted, but the chains overlap. In `5, 7, 8` and `6`, the 6 belongs inside the first chain. So reading one chain after another gives the wrong order.

The simplest fix is to collect every value and sort them all. That is correct. With `N` values it takes O(N log N) time, and it throws away the order each chain already has.

### Join two chains

Take only two chains. Nothing behind a front node is smaller than that front. So the smallest value left is always one of the two fronts.

Take the smaller front, link it after the last node taken, and move on in its chain. When one chain runs out, link on whatever is left of the other. This is the merge step of merge sort.

The picture below joins two chains. Watch the two fronts: no other node is ever compared. At the end, one link attaches the leftover.

<figure data-figure="two-chains"></figure>

### Join them all

Two sorted chains become one sorted chain, so we can join the result again. The question is which chains to join, and when.

We could join the second chain to the first, then the third to that result, and so on. But the result keeps growing, and each join may walk all of it again. With 100 chains of 100 nodes, that can be about 500,000 steps.

A node is walked at most once for each join it takes part in. So give every node few joins. Put the first nodes of the chains in a list, and join neighbours: first with second, third with fourth. That is one round, and it leaves about half as many chains. Repeat until one chain is left.

The picture below takes the five chains of the fourth example. Watch each level: every node goes up once.

<figure data-figure="rounds"></figure>

Then follow the `child` links of the last chain and collect the values. The old `next` links are still there, but nothing follows them any more.

Splitting the work into pairs like this is divide and conquer, worked from the bottom up.

### Why it is correct

Each join takes two sorted chains and gives one sorted chain holding all their nodes. So after every round, the remaining chains are sorted, and together they hold every node. When one chain is left, it is the answer.

Two slips lose values:

- **Dropping the leftover.** On `3, 8, 12` and `5, 9`, the second chain runs out first. Stop there, and the 12 is lost.
- **Dropping the chain with no partner.** With five chains, the last one must move to the next round unchanged. Leave it out, and the fourth example loses its 2 and its 4.

### Cost

Let `n` be the number of top-level nodes. Each round roughly halves the number of chains, so there are about log n rounds. Each round walks every node at most once. That is O(N log n) time. For 100 chains of 100 nodes it is 7 rounds, so at most 70,000 steps.

The nodes are relinked, not copied. The list of first nodes takes O(n) extra space, besides the returned list of `N` values.

### The other way: a min-heap

A min-heap, a structure that hands back its smallest item quickly, can hold the front of every chain at once. Take the smallest, output it, and put in the next node of its chain. Each of the `N` nodes costs O(log n), so the time and space match the rounds. It never changes the input's links.
