## Try every swap

Many swaps can make the list smaller. We need the one that makes it smaller by the least, and it isn't obvious which that is.

We can always find it by checking. Try every pair of positions. A swap makes the list smaller only if it puts a smaller value first. Of the lists that are smaller, keep the largest. The picture below does this on the third example.

<figure data-figure="every-swap"></figure>

It is correct, because no swap is skipped. But n values have about n²/2 pairs, and each one takes up to n steps to copy and compare. That is O(n³) time. For 10,000 values it is far too slow. The copy and the best list take O(n) space.

## Swap the largest smaller value from the right

Look at which swap won. Three swaps changed the 6 at position 1, and all of them lost to the swap that left it alone. The first place that changes decides. So among the smaller lists, the one that changes latest wins.

That turns the search into two questions.

### Which place should change?

It is the rightmost value with a smaller value somewhere after it. Walk in from the right end to find it. As long as the values never fall from left to right, that tail is in order. Its smallest value is then its first one. So comparing each value with its neighbour is enough.

The picture below runs this on `arr = [6, 5, 2, 4, 4, 5]`. Watch the rows of swaps go, one comparison each.

<figure data-figure="last-drop"></figure>

This place is the last drop, the last value that is larger than the one right after it. The 6 is larger than its neighbour too. A scan from the left would stop there and return `[5, 6, 2, 4, 4, 5]`, which is smaller than it needs to be.

### Which value should replace it?

The value at the drop should go down by as little as possible. So swap in the largest value in the tail that is still below it. The tail is in order, so that is the first smaller value we meet from the right.

If that value appears more than once, take its leftmost copy. Watch where the 5 lands.

<figure data-figure="pick-partner"></figure>

The last check is easy to forget. Here is a version without it, on `arr = [3, 1, 1, 3]`.

<figure data-figure="wrong-copy"></figure>

### Why nothing better exists

A swap that starts after the drop can't make the list smaller. One that starts before it changes the list sooner. So its result is either larger than `arr`, or smaller than ours. Among swaps from the drop itself, a higher value there wins. If two swaps put the same value there, the one that puts the old value further left wins.

### When there is no drop

If the values never fall, the list is already in its smallest order. The walk runs off the left end, and we return the list as it is. Equal neighbours are not a drop: treating them as one goes wrong on `arr = [1, 4, 4, 4, 8]`.

<figure data-figure="no-drop"></figure>

### Cost

Each walk goes over the list at most once, so this is O(n) time. The returned copy takes O(n) space. Swapping inside `arr` would need only O(1).
