## Rescan the array after every removal

Each removal changes only one position. But it can cut the largest segment in two, and then you need sums you have never worked out.

The simplest way is to work everything out again. Keep a list of which positions are removed. After each removal, read the array from left to right with a running sum. A gap sets the running sum back to 0. The most it reaches is the answer for that removal.

The picture below runs this on the third example. Watch the running sum grow along each segment and fall at each gap.

<figure data-figure="read-again"></figure>

It is correct, because every segment is added up after every removal. But it reads all n positions n times, so it takes O(n²) time. For 100,000 numbers that is 10 billion reads. It uses O(n) space.

## Add the elements back in reverse with union-find

Splitting is the hard part. When a number leaves the middle of a segment, the segment's sum says nothing about the sum of each half.

Joining is easy. Two segments and the number between them have the sum of all three. And we know every removal before we start, so we can run them backwards. Start with everything removed, then put the numbers back, last removal first. Each return only joins segments.

The array before a number returns is the array right after that number was removed. So at each step we do two things, in this order:

1. Write the largest sum so far as the answer for this removal.
2. Put the number back and join it with a filled neighbour on its left and on its right.

All values are positive, so a joined segment is larger than its parts. The largest sum can only grow on the way back, and one variable is enough to hold it.

The picture below fills the third example again. Watch the answers appear from the last to the first.

<figure data-figure="put-back"></figure>

### Finding a segment's sum

When a number returns, we need the sum of the segment beside it. Updating a sum on every position of a segment would be slow. So each segment keeps one sum, in one place.

Every index has a parent, and an index that is its own parent is a root. Follow parents from any index and you reach the root of its segment, where the sum is kept. To join two segments, point one root at the other and add the two sums. This is called union-find.

The picture below shows the same run again, this time as links between indices.

<figure data-figure="roots"></figure>

### Why it's correct

Before step `i`, going backwards, the numbers in the array are exactly the ones removed after query `i`. So the largest sum at that moment is `answer[i]`. Each join happens when two segments first touch, so the roots always match the real segments.

A returning number can have a filled neighbour on either side. The picture below checks only the left one, on `nums = [1, 1, 1]` with `removeQueries = [0, 1, 2]`. The first answer comes out as 1, not 2.

<figure data-figure="one-side"></figure>

Writing the answer after the join is the other common slip. It shifts every answer by one removal.

### Cost

Each number returns once and joins at most twice. Each join follows parents up to two roots. The code also shortens the path as it climbs, pointing indices closer to the root. That makes the whole run O(n log n) time. The parents, sums and marks take O(n) space.

A sum can reach 100,000 × 10⁹, or 10¹⁴, so it needs a 64-bit integer.
