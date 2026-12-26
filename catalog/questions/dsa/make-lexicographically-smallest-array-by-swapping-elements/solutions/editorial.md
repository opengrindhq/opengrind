## Join every pair that can swap

A swap is allowed only between close values, but swaps can follow one another. So the hard part is knowing how far a value can travel.

In the first example the limit is 2. The 5 and the 1 differ by 4, so they can't trade. The picture below gets them into each other's places anyway, with the 3 as a go-between.

<figure data-figure="chain"></figure>

The 3 ends up where it started. So a chain of allowed trades lets the two values at its ends change places, and nothing else moves. That means all the positions linked by such chains form one group, and a group can hold its values in any order.

The simplest way to find the groups is to check every pair of positions. If two values are within the limit, their groups become one. Union-find does this: each position points to a parent, and following parents leads to the group's root.

The picture below checks every pair of the first example. Watch the parents. At the end positions 0, 1 and 3 lead to root 3, and positions 2 and 4 lead to root 4.

<figure data-figure="join-pairs"></figure>

Then sort each group's values and put them back, smallest first, from the group's earliest position on.

This is correct, but 100,000 values make about 5 billion pairs. That is O(n² · α(n)) time, where α(n) is a factor that stays below 5. It uses O(n) space.

## Sort the values and cut them into blocks

Most of those checks tell us nothing new. Put the values in order, and only neighbours need comparing. If the gap from one value to the next is over the limit, everything after it is out of reach of everything before it.

The picture below shows the first example on a number line. Watch the gap between 5 and 8. It is the only one over 2, so it splits the values into two blocks.

<figure data-figure="cut"></figure>

Each block is one group. Now its positions take its values back. The front of the list counts most, so the smallest value goes to the earliest position. To do this, sort the block's positions too. The picture below places one value at a time.

<figure data-figure="refill"></figure>

### Why it's correct

Inside a block, every gap between neighbours is within the limit, so a chain links any two values. Any order can be reached, and smallest first is the best one. Between blocks, every pair is more than the limit apart, so no value ever leaves its block. The blocks never compete for a position, so the best order for each gives the best list.

### The mistake to avoid

Measure each gap from the value just before, not from the first value of the block. A long chain can climb far above its first value and still be one block. The picture below makes that mistake on `[4, 1, 3, 2]` with a limit of 1, where the right answer is `[1, 2, 3, 4]`.

<figure data-figure="cut-from-first"></figure>

### Cost

Sorting the values takes O(n log n) time. Sorting the positions inside the blocks costs no more than that in total, and the walk over the gaps is O(n). So the whole thing is O(n log n) time. The sorted order, the block's positions and the answer take O(n) space.
