## Sort the whole array

Both runs are in order, but their values are mixed together once you put them side by side. The simplest answer is to call the language's own sort on `arr`.

It is correct, because a sort works on any input. It takes O(n log n) time, and up to O(n) extra space, depending on the language. In an interview, though, the next question is what we know that the sort was never told. The array is two pieces that are already in order.

## Find the split and merge the runs

First find where the second run starts. Inside a run the values never go down. So a value lower than the one before it must begin a new run. There are only two runs, so this happens at most once.

The picture below draws the values as columns. Watch for the first step where the right column is the lower one.

<figure data-figure="find-drop"></figure>

If the values never drop, as in `10, 20, 30, 40`, the array is already sorted. Then `split` stays at `n`, and the second run is empty.

Now we have two sorted runs. The smallest value of all is at the front of one of them, because everything else sits behind a value no larger than itself. So compare the two fronts and write the smaller one into place 0. Then do the same for place 1, and so on. This is the merge step of merge sort.

There is a danger, because the answer goes back into the same array. The picture below writes straight away, while the first run is still being read from `arr`.

<figure data-figure="no-copy"></figure>

The first write already destroys the 3. The code then reads the wrong values and can't tell.

The fix is to copy the runs out first, into `first` and `second`. Every value then has a safe copy, and `arr` is free to be overwritten. In the picture below, watch the two front values: the smaller one always goes to the next place.

<figure data-figure="merge"></figure>

When one run is used up, the rest of the other is already in order, so it is copied as it is.

### Why it's correct

Each place gets the smallest value still waiting, so `arr` is filled in sorted order. Every value is copied once and written once, so none is lost or repeated. When the two fronts are equal, either can go first.

The split must be found, not guessed. Cutting at the middle works on the first example only because its runs have the same length. On `2, 3, 4, 5, 6, 7, 8, 1` the right half is `6, 7, 8, 1`, which is not sorted. The 1 stays stuck behind the 8 and is written last.

### Cost

The scan looks at each value at most once. The merge writes each place once, after at most one comparison. That is O(n) time. The two copies hold `n` values together, so the extra space is O(n).
