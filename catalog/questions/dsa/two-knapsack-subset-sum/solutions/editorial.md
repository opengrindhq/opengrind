## List every packing

Filling one knapsack well can spoil the other. Take the items 4, 6, 3 and 9, with room for 5 in the first knapsack and 7 in the second. The 4 and the 3 fill the second one to the top. But then the 6 and the 9 are both too heavy for the first, so the total is 7.

Leave some room in the second knapsack and we do better. The 4 goes in the first and the 6 in the second, for a total of 10.

So start with a method that can't be fooled: try every packing. An item goes into the first knapsack, into the second, or into neither. Keep a list of packings, and write each one as two numbers, the weight in each knapsack. For every item, each packing on the list stays, and gives a new one for each knapsack that still has room.

The picture below does this for the first example. Watch for the two orange boxes at the end.

<figure data-figure="packings"></figure>

No packing is missed, so the best total is right. But one item can turn each packing into three. For `N` items the list can reach 3^N packings, so this takes O(3^N) time and O(3^N) space. With 100 items it would never finish.

## Mark the pairs of weights you can reach

Look at the orange boxes again. One packing holds 2 and 3 in the first knapsack. The other holds only the 5. For every item still to come, they are the same: the first knapsack holds 5 and the second holds 0.

So which items we packed doesn't matter. Only the weight in each knapsack does, and there are few such pairs.

Keep a grid, `reach`, with a row for each weight in the first knapsack and a column for each weight in the second. The cell `reach[a][b]` is true when some packing puts exactly `a` in the first and `b` in the second. The empty packing makes `reach[0][0]` true.

Now add the items one at a time. An item of weight `x` can turn `reach[a][b]` true in two ways:

- **It goes in the first knapsack.** Then `reach[a - x][b]` was true before it.
- **It goes in the second.** Then `reach[a][b - x]` was true before it.

A cell that is already true stays true, because the item can be left out. The picture below adds the same three items.

<figure data-figure="reach"></figure>

At the end, the answer is the largest `a + b` over the true cells. Saving small answers to build bigger ones like this is called dynamic programming. This is the 0/1 knapsack, where each item is used at most once, with two capacities instead of one.

### The order of the walk

We keep one grid and change it in place, so the order matters. The next picture walks each item from the smallest weights up.

<figure data-figure="up"></figure>

The red cells read a cell that this same item had just turned true. So the item was packed twice. Walk from the largest weights down instead, on both sides.

<figure data-figure="down"></figure>

A cell reads only smaller weights: a cell higher up, or one further left. Going down, those come later in the walk. So they still show what was true before this item.

### Why it's correct

Before the first item, only the empty packing is true, which is right. Each item is then left out, put in the first knapsack or put in the second, and the grid covers all three. So after the last item, every packing that fits has its cell, and no other cell is true.

Keep the two capacities apart. Suppose both knapsacks hold 5, and the items are 6 and 4. One bag of 10 would take both items. But the 6 fits in neither knapsack, so the answer is 4.

### Cost

For each item we visit `(w1 + 1) × (w2 + 1)` cells, with constant work in each. That is O(N · W1 · W2) time, about a million visits at the limits. The grid takes O(W1 · W2) space.
