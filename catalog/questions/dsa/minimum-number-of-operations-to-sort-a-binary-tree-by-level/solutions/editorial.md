## Simulate the swaps

Sorting a level is easy. The hard part is knowing that you used the fewest swaps.

Values can only move within their level, so each level is a separate job. Add up the swaps of all the levels.

For one level, sort a copy of its values. The copy says which value each position needs. Go from left to right. When a position holds the wrong value, search the rest of the level for the right one and swap it in.

The picture below does this on the fourth example. Its levels read `5`, then `8, 2`, then `7, 3, 9, 1`.

<figure data-figure="swap-home"></figure>

Every swap puts one value home for good. The next section shows why no plan can use fewer.

The slow part is the search. Each wrong position scans the rest of its level again. In a full tree of 100,000 nodes, the bottom level alone has 34,465. With shuffled values, that is about 300 million looks. The time is O(n²) in the worst case, and the space is O(n).

## Count the loops

We were asked for the number of swaps, not for the sorted tree. Can we get the number without moving anything?

Ask each position one thing: where does the value I need sit now? Draw an arrow to that place.

<figure data-figure="loops"></figure>

The arrows always form separate loops. A position that already holds its value is a loop of one. The standard name for such a loop is a cycle.

Now look at a swap as something that changes loops. The next picture tries two different swaps on the same level.

<figure data-figure="one-swap"></figure>

**A swap adds at most one loop, and a sorted level has one loop for each position.** So a level needs at least its size minus its number of loops. Cutting one position off a loop with each swap reaches exactly that. A loop of `c` positions therefore costs `c - 1` swaps.

So the code only counts. Sort the positions of a level by the values they hold. The first position in that order holds the value position 0 needs, the next one holds what position 1 needs, and so on. Those are the `arrows`. Walk each loop once, mark its positions, and add its length minus one.

<figure data-figure="count-loops"></figure>

The three levels need 0, 1 and 2 swaps, so the answer is 3.

### Where near-misses break

Counting pairs that are out of order gives the number of swaps between neighbours. Here any two nodes on a level may swap. On a bottom level of `3, 2, 1, 7`, three pairs are out of order, but swapping 3 and 1 fixes them all.

Counting the wrong positions and halving works only when every loop has two positions. On `2, 3, 1`, three positions are wrong and half of that rounds down to 1. The level is one loop of three, so it needs 2.

Without the marks, a loop is counted again from each of its positions. On `7, 6, 2, 1`, two loops of two would count as four swaps instead of two.

### Cost

Sorting the positions of every level takes O(n log n) time in total. The walks visit each position once, which adds O(n). The level, the arrows and the marks take O(n) space.
