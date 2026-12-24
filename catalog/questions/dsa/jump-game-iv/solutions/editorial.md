## Rescan the equal values

A step moves by one, but a jump between equal values can cross the whole list. The best route may even go backwards first. So we can't tell from an index's position how many jumps it takes.

What helps is that every jump costs the same. Search outward from index 0: first everything one jump away, then everything two jumps away, and so on. The first time we reach an index is then the cheapest way to it. This is called breadth-first search, or BFS. It keeps the indices to visit in a queue, a line where the first in is the first out.

To find equal values quickly, first build a hash map from each value to the indices that hold it. Call those indices the value's group. For each index we take, we try the cell on its left, the cell on its right, and its whole group.

The picture below runs this on the first example. Watch the list at the bottom right: the same group keeps coming back.

<figure data-figure="rescan"></figure>

The answer is right, but the work repeats. If `k` indices share a value, each of them reads all `k` members, which is k² reads. With 50,000 equal values that is up to 2.5 billion reads. So the time is O(n²) in the worst case. The space is O(n).

## Breadth-first search that spends each value once

Could we skip the search and always take the longest jump? The picture below tries that on the test `greedy-trap`.

<figure data-figure="farthest"></figure>

The longest jump went past the index that mattered. So we keep the search, and remove the repeated reading instead.

The first index taken with some value, at `d` jumps, puts its whole group at `d + 1` jumps or fewer. Any other index with that value is taken later, at `d` jumps or more. From there, the group would cost at least `d + 1`. A second reading can't improve anything, so read each group once and drop it.

The picture below runs this on the first example, one index at a time, round by round. A round is every index at the same number of jumps. Watch the groups disappear as they are read, and compare the list of reads with the one above.

<figure data-figure="once"></figure>

### Why the first arrival is the fewest

A round holds exactly the indices that need that many jumps. Everything new that it reaches goes into the next round, one jump further on. So when the last index turns up in a round, no earlier round had it, and no shorter route exists.

Dropping a group doesn't change this. By then, every member has already been reached.

### Two near misses

It is tempting to drop the step to the left, since the goal is on the right. In `step-back-trap`, that gives 4 jumps instead of 3. The best route steps back to an index whose value also sits at the end.

A list with one element needs 0 jumps. Checking for the last index only when a jump lands on it misses `single-cell`, where no jump is ever made. Check each index as it is taken.

### Cost

Each index is taken at most once and tries two cells beside it. Each group is read at most once, and all the groups together hold `n` indices. With a hash map, that makes the time O(n) on average. The groups, the reached marks and the two rounds take O(n) space.
