## Make the swaps

Some neighbours may swap and some may not. So it isn't clear which orders of the array we can reach.

The simplest way to find out is to try. Sort with the allowed swaps themselves. Take the values from left to right. Walk each one left past every bigger value, one swap at a time.

The picture below does this on the first example. Compare the two rows as you step.

<figure data-figure="real-swaps"></figure>

Three swaps sort it. Now try an array where the walk gets blocked. Watch what happens when 3 meets 9.

<figure data-figure="stuck"></figure>

Both 9 and 3 are odd. For 3 to pass 9, the two must be neighbours at some moment and then swap, and that swap is never allowed. So one blocked pair settles it: the answer is 0.

This is correct, but it can be slow. Put 5,000 large odd values in front of 5,000 small even ones. Every even value must pass every odd one, which is 25 million swaps. That is O(n²) time, plus O(n) space for the copy we move values in.

## Sort a copy and compare each parity

We only want a yes or no, so we don't need the swaps. Look at what they can never change.

Every swap trades one even value and one odd value. So two even values never pass each other, and neither do two odd values. The even values keep their order forever, and so do the odd ones. Whether a value is even or odd is called its parity.

The sorted array is the goal. So the even values of `arr` must already come in the order the sorted array has them. The same goes for the odd values. The picture below checks one kind at each step.

<figure data-figure="two-orders"></figure>

### Why matching orders are enough

Suppose both orders match, but the array isn't sorted yet. Then some two neighbours are out of order. They can't be of the same kind, because each kind already climbs. So one is even and one is odd, and they may swap.

Each such swap leaves one fewer pair out of order. Keep going and no such pair is left, so the array is sorted.

### Cost

Sorting the copy takes O(n log n) time. The copy and the picked-out values take O(n) space.

## Remember the last even and the last odd

The sorted copy only told us one thing: each kind must climb from left to right. We can check that without sorting.

Read the array once. Keep the last even value and the last odd value. A new value must not be smaller than the last value of its own kind. In the picture below, each kind has a lane. Watch the small grid, which holds the last value of each lane.

<figure data-figure="two-lanes"></figure>

One comparison for each value is enough. If every value is at least the last one on its lane, the whole lane climbs. Equal values are fine, so only a strictly smaller value gives 0. If the pass reaches the end, as it does on the first example, the answer is 1.

### The trap

It is tempting to compare each value with its left neighbour. The picture below does that on `[3, 2, 1]`.

<figure data-figure="neighbours-miss"></figure>

The 2 sits between the two odd values and hides them from each other. Comparing with the last value of the same kind finds them, however far apart they are.

### Cost

Each value takes one comparison, so this is O(n) time. Only two values are kept, so it is O(1) space.
