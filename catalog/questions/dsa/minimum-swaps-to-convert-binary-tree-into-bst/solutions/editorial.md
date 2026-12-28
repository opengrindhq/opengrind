## Order the slots, then count cycles

The tree never changes shape. Only the values move. So two things are hard to see: where each value must end up, and how few swaps can take them all there.

We could try every swap, then every swap after that. But 3,000 nodes give about 4.5 million swaps to choose from each time. That is hopeless.

Call index `i` slot `i`. The key is that each value has only one slot where it can end.

### Which slot each value belongs in

In a binary search tree, a node is larger than everything on its left and smaller than everything on its right. So read the left side first, then the node, then its right side. The values must come out sorted. This is called an in-order walk.

The walk depends on the shape alone, so we can do it on this tree before fixing it. The picture below reads the fourth example. Watch the row of values: in a search tree it would only rise.

<figure data-figure="reading-order"></figure>

Now write the sorted values under the slots in reading order. That gives each slot the value it must hold. The next picture looks up each value and notes the slot it belongs in.

<figure data-figure="where-each-belongs"></figure>

### How many swaps that takes

Draw an arrow from each slot to the slot its value belongs in. Every slot has one arrow out and one arrow in. So the arrows form closed loops, called cycles.

Take one loop of four slots. The picture below swaps its values home. Each swap sends one value home, and the last swap sends two.

<figure data-figure="one-loop"></figure>

So a loop of `k` slots takes `k - 1` swaps. A value already in place is a loop of one, and it takes none.

Every slot is in exactly one loop, and each loop saves one swap. The answer is the number of slots minus the number of loops. The picture below counts them.

<figure data-figure="count-loops"></figure>

### Why no plan does better

In the finished tree every value is home, so there are `n` loops of one slot each. One swap changes the arrows of only two slots. It can split one loop into two, or join two into one. So each swap adds at most one loop. Going from `cycles` loops to `n` loops takes at least `n - cycles` swaps, and we use exactly that many.

### Sorting the array is not enough

A tempting shortcut is to sort the array itself and count those swaps. But array order runs level by level, so the smallest value would land on the root. On `arr = [3, 2, 1]` this returns 1, and the answer is 2.

<figure data-figure="array-order"></figure>

### Cost

The walk reads each slot once, and following the arrows visits each slot once. Sorting the values takes the most time, so the total is O(n log n). The reading order, the arrows and the visited marks each hold one entry a slot, so the space is O(n).
