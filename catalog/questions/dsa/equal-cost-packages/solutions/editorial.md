## Match items one by one

Every package must reach the same total, but nobody tells you which total. So try them all and keep the best.

Costs are never negative, so no total is below 0. A package holds at most two items, so no total is above twice the largest cost.

For one total, walk through the items. An item that costs exactly the total is a package alone. Any other item needs one exact partner cost, so search the rest of the list for an unused item with that cost. Every item with that cost is as good as another, so take the first one.

The picture below runs this on the costs 3, 3, 1, 2. Each step tries one total. Look at the package numbers: a number that appears twice is a pair.

<figure data-figure="item-by-item"></figure>

Total 3 gives the most packages, 3: two items alone, and 1 with 2.

This is correct but slow. For each total, every item may search the whole list. With `n` items and largest cost `V`, that is O(V × n²) time. For 2,000 items and costs up to 1,000, that can be about 4 billion checks. The package numbers take O(n) space.

Much of this work repeats. At total 5, each 3 needs a 2. Both 3s search the list, so the same question is asked twice.

## Try every target total

Items with the same cost need the same partner, so handle them together. Count how many items have each cost in a hash map, a structure that finds the count for a cost in one step.

For one total, each cost falls into one of three cases:

- **The cost is the total.** Each of its items is a package alone.
- **The cost is half the total.** Its items pair with each other, so halve the count and round down.
- **Any other cost.** It pairs only with `target - cost`. The smaller of the two counts is the number of pairs. Count the pair once, from its smaller cost.

The picture below tries the same totals on the same items. Each step counts one group of packages. Watch total 3, where two groups add up.

<figure data-figure="by-cost"></figure>

### Why no item is used twice

For a fixed total, each cost has exactly one partner cost. So the groups never share an item, and each can be made as large as possible on its own. Their sum is the most packages for that total. We try every total that can work, so the best one is found.

### The trap with zeros

Zero needs care. When the total is 2, a 0 and a 2 add up to it. But each 2 is a package alone already. Pairing it with a 0 would use one more item for the same one package. So a cost equal to the total never takes part in a pair.

The picture below shows this on `[0, 2, 2, 0]`.

<figure data-figure="zeros"></figure>

Counting the 0 and 2 pairs as well would give 4 packages, but only 2 are possible.

### Cost

Counting the items takes one pass. Then there are `2V + 1` totals, and each looks at every different cost once. With `D` different costs, that is O(n + V × D) time. Here it is about 2 million steps at most. The counts take O(D) space.
