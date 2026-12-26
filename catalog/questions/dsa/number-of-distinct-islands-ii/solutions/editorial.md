## Name each island's shape, then count the names

Finding the islands is routine. The hard part is seeing that two of them match, because one may be moved, turned and flipped all at once.

The simplest way is to compare every pair, trying each turn and flip of one against the other. A 50 by 50 grid can hold 1,152 islands of one cell each. That is about 660,000 pairs, with up to eight tries for each.

### Collect the cells

Scan the grid row by row. Land not seen yet starts a new island. Follow the land from there, up, down, left and right, with a stack of cells still to visit. This walk is called a flood fill.

In the picture below, watch the list under the grid. It holds one island's cells, and starts again when the second island is met.

<figure data-figure="collect"></figure>

### Give each shape one name

A shape can be drawn in only eight ways: four turns, each with or without a flip. Two islands of one shape make the same eight copies, whichever of them we start from.

So we make all eight copies of an island. We slide each copy so that its smallest row and column are 0, and sort its cells. That sorted list is the copy's **key**. Keys are compared cell by cell, like words in a dictionary, and the smallest of the eight is the island's **name**. Any fixed order would do: the Java and JavaScript code compares the keys as text.

The code makes the copies in two halves: four flips as the island stands, then the same four with rows and columns swapped. Watch the green boards below. The two islands stand differently, but the same copy turns green for both.

<figure data-figure="eight"></figure>

Every name goes into a set, which holds each item once. The size of the set is the answer. No pair of islands is ever compared. An interviewer may call this name a canonical form.

### Why it's correct

If two islands have one shape, their eight keys are the same, only in another order. So the smallest is the same too.

The other way round, suppose two names are equal. Then some copy of one island is exactly some copy of the other. Undo the slides, turns and flips, and one island lies on the other.

Leaving out the flips breaks the first half. The picture below turns the L and the J of the second example. No turn of the J is a turn of the L, until the J is flipped.

<figure data-figure="flips"></figure>

Two shortcuts fail on small tests:

- **Turning only.** On `mirror-pair`, an L and a J, the count is 2 and the answer is 1.
- **Comparing the cells as they stand.** On `turned-pair`, an upright domino and a flat one, the count is 2 and the answer is 1.

### Cost

The scan and the walk look at each cell a fixed number of times, which is O(mn). An island of `k` cells is copied and sorted eight times, which is O(k log k). Together the islands have at most `mn` cells, so the time is O(mn log(mn)).

Space is O(mn), for the `seen` table, the stack, the copies and the names.
