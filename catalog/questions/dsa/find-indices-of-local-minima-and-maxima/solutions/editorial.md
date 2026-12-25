## Check every index

Finding minima and maxima sounds as if you must study the shape of the whole array: where it falls, where it turns, where it rises again. You don't.

The definition names only the neighbours. An inner index has two of them, and an end has one. So the plain brute force is to take each index, look at the values beside it, and ask two questions. Is this value lower than every neighbour it has? Is it higher than every neighbour it has?

That is at most two neighbours for each index, so there is no slow part to remove. **No value further away can change the answer for an index, so one look at its neighbours settles it for good.** The brute force is already the best solution, and the work is in getting the ends and the ties right.

The picture below runs this on the first example. Watch the two rows under the columns: in this example, every index joins a row as soon as it is tested.

<figure data-figure="scan"></figure>

The code gathers the neighbours that exist, at `i - 1` and `i + 1`, and skips a position outside the array. The two tests then need no special case for the ends.

### Why both sides matter

A tempting shortcut compares each value only with the one on its left. The picture below runs it on `[1, 5, 9]`.

<figure data-figure="left-only"></figure>

The 5 is higher than the 1 but lower than the 9, so it is neither a minimum nor a maximum. An inner index needs both neighbours to agree.

### Ties and empty rows

"Strictly" means a tie fails both tests. The picture below runs the scan on three equal values.

<figure data-figure="ties"></figure>

Code that uses `<=` and `>=` would put every one of these indices in both rows. One tie is enough to rule an index out. In `[3, 1, 1, 2]` each 1 is lower than one neighbour but ties with the other, so there is no minimum at all.

A row that is still empty at the end becomes `[-1]`. Leaving it as `[]` is a wrong answer.

### Why it's correct

Every index is tested, the two ends included, so none is missed. The two tests are the definition itself, so no index joins a row by mistake. Going from left to right adds indices in increasing order, so the rows need no sorting.

### Cost

Each index is compared with at most two neighbours, so the time is O(n). It can't be lower, because one unread value could change the answer. Apart from the two rows it returns, the code keeps only a few variables, so the extra space is O(1).
