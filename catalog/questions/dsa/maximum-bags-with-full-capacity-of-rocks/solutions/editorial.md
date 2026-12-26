## Scan for the cheapest open bag each time

Every full bag counts the same, but some take far more rocks to fill than others. So the question is which bags to spend the rocks on.

The simplest rule is to take the bags as listed, and fill each one the spare rocks cover. The picture below runs it on example 4. Watch how many rocks the first bag takes.

<figure data-figure="listed-order"></figure>

Bag 0 takes 6 of the 8 rocks, and the count goes up by only one. Those rocks could have filled bags 2 and 3 instead.

What a bag costs is its **gap**: its capacity minus the rocks already in it. A bag's capacity alone doesn't tell you the cost. Bag 4 is the biggest, and it is already full.

So spend rocks where one more full bag costs the least. Each round, look at every bag still waiting and pick the smallest gap. If the rocks cover it, fill that bag. If not, stop. The grid in the picture below counts the looks.

<figure data-figure="scan"></figure>

This fills 4 bags, one more than before. But five bags took 15 looks. With 50,000 bags it can be over a billion. That is O(n²) time, and O(n) space for the gaps and the waiting bags.

## Sort the gaps, fill from the smallest

Filling one bag never changes another bag's gap. So the order the scan finds is fixed from the start, and sorting the gaps once gives the same order.

Then the smallest gap left is always the next one. Walk along the sorted gaps and pay each one while the rocks cover it. The picture below runs this on the same bags. The highest white rock says how many are left.

<figure data-figure="walk"></figure>

Five looks replace 15, and the answer is the same.

### Why no other choice wins

Compare groups of the same size. The four smallest gaps need no more rocks than any other four, and the five smallest no more than any other five.

In the example, the five smallest gaps need 13 rocks, and there are only 8. So no group of five fits, and 4 is the most. Taking the best-looking choice each time and never undoing it is called a **greedy** algorithm.

### The traps

- **Sorting by capacity.** A small bag can be empty, and a big one almost full. With `capacity = [3, 6, 6]`, `rocks = [0, 5, 5]` and 3 spare rocks, the smallest bag takes them all. The answer is 2, from the two bigger bags.
- **Stopping at the first listed bag that doesn't fit.** That stop is safe only once the gaps are sorted. In listed order, a cheaper bag may still come later.
- **Asking for more rocks than the gap.** Exactly enough is enough. One bag with a gap of 2 and 2 spare rocks can be filled.
- **Skipping bags that are already full.** Their gap is 0, and they count.

### Cost

For `n` bags, sorting takes O(n log n) time. The walk after it looks at each gap at most once, which adds O(n). The list of gaps takes O(n) space.
