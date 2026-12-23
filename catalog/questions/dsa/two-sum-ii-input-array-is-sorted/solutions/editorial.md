## Check every pair

Two values in the list add up to the target, but we don't know where either one sits.

The simplest way is to add every pair and compare the sum with the target. The first pair that matches is the answer.

The picture below walks the first example, `numbers = [1, 3, 4, 6, 10]` with target 10. The grid beside the list has a cell for every pair: the row is the earlier value, the column the later one. A miss is crossed out.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But each sum settles only one cell. With 30,000 values there are about 450 million cells, so this is O(n²) time and O(1) space. It also never uses the fact that the list is sorted.

## Search for each partner

Each value needs one exact partner: the target minus itself. With target 10, the 1 needs a 9.

The list is sorted, so we can find that partner by binary search. Look at the middle of the values after this one. If the middle is too small, everything before it is too small as well. If it is too big, so is everything after it. Either way, about half of what is left is ruled out.

Watch the grid in the picture below. One look can now cross out several cells of a row.

<figure data-figure="partner-search"></figure>

Search only the values after the current one. A search over the whole list can find the value itself. On `numbers = [5, 5]` with target 10, it returns position 1 twice. The search must also reach the last value, or `[1, 2, 8]` with target 9 finds nothing.

Each search takes O(log n) time, and there can be one for every value. That is O(n log n) time and O(1) space. But every search starts from nothing. What the last one ruled out is forgotten.

## Walk in from both ends

Add the smallest value and the largest one. In the example, 1 + 10 = 11, which is too big.

The 10 was just added to the smallest value there is. Any other partner makes the sum at least as big. So 10 can't be in the answer, and one sum has ruled out every pair it is in.

The same works at the other end. When the sum is too small, the left value was just added to the largest value still in play. It is too small with all the others too, so it can go.

So keep one position at each end:

1. Add the two values.
2. If the sum is the target, return the two positions.
3. If it is too small, move the left end right. If it is too big, move the right end left.

The picture below runs this on the same list. Watch the grid: a sum that is too big crosses out the rest of a column, and one that is too small crosses out the rest of a row.

<figure data-figure="walk-in"></figure>

Moving two positions toward each other like this is called two pointers.

### Why nothing is missed

A value is dropped only when no partner still in play can reach the target with it. Its pairs with values dropped earlier were ruled out when those values went. So the answer's two values are never dropped, and the ends must reach them.

Equal values need no special case. The loop runs only while left is before right, so the two positions always differ. On `[5, 5]` with target 10, the first sum is the answer.

The code counts from 0 and the task counts from 1, so add 1 to both positions when returning.

### Cost

Each sum that misses drops one value, so there are at most n - 1 sums. That is O(n) time. Only the two positions, their values and the sum are stored, so it is O(1) space.
