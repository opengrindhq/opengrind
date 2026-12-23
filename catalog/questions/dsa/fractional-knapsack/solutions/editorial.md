## Pick the best item again and again

A big item can be worth a lot and still be a poor use of the room. A small one can be the reverse. What should we compare?

Any item can be cut, so think of the knapsack one unit of weight at a time. An item worth 40 that weighs 8 is really eight units worth 5 each. That number, value divided by weight, is the item's rate. Each unit of room should hold a unit with the highest rate we can still get.

So look over the unused items and find the one with the highest rate. Pack as much of it as fits. Then look again, until the knapsack is full or the items run out.

The picture below runs this on the fourth example. Each cell of an item is one unit of weight, and shows what that unit is worth. Watch the table at the bottom too: every round looks at the items again.

<figure data-figure="pick-best"></figure>

The answer is right, but the looking is slow. Each round scans up to `n` items, and there can be `n` rounds, so this is O(n²) time. It keeps the rates and a list of unused items, so it takes O(n) space. For 100,000 items that can mean about 5 billion looks.

## Sort by value per unit of weight

A rate never changes, so there is no need to look for the best one again and again. Sort the items by rate once, highest first. Then every item we meet is the best one left.

Walk the sorted items. Take each one whole while it fits. When one doesn't fit whole, take the part that does. The knapsack is then full, so stop.

The picture below shows the same items after the sort. Watch how the walk only goes down.

<figure data-figure="sorted-fill"></figure>

Always taking the best choice in front of you, and never going back on it, is called a greedy algorithm. This problem is the fractional knapsack.

### Why nothing better is missed

When the knapsack is full, no unit outside has a higher rate than any unit inside. Any other full packing trades some units inside for units outside. Each trade swaps a unit for one worth the same or less, so the total can't grow. Leaving room empty can't help either, because every item is worth something.

If everything fits, we pack it all, and nothing can beat that.

This works only because items can be cut. If each item had to be taken whole, the last piece of room could go to waste, and rate order could lose.

### The order that looks right

Sorting by total value is the tempting mistake. The picture below runs it on the same items. The item worth 40 goes in first and takes most of the room.

<figure data-figure="value-first"></figure>

The test `value-trap` catches it too: total value gives 125, and the answer is 150. Sorting by weight, lightest first, fails on `lightest-first-trap`. There a unit worth 1 takes room from a unit worth 5.

### Cost

Sorting takes O(n log n) time, and the walk looks at each item at most once. The rates and the sorted order take O(n) space.
