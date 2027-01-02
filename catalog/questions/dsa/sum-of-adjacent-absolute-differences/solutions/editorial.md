## Split the index range

Adding up the differences is easy with a loop. The hard part is doing it with recursion, where it is easy to lose a pair between two smaller ranges.

Start with the loop. Walk from `lo` to `hi - 1`, and at each index add how far the value is from the next one. A range of `n` values has `n - 1` pairs, and each is read once. That is O(n) time and O(1) extra space, and no method can read fewer pairs.

So recursion won't save time here. What it teaches is how to split a range into smaller questions and put the answers back together. The same shape works on harder questions, where a loop is not enough.

Split the range in the middle. Every neighbouring pair is now in one of three places:

- inside the left half,
- inside the right half,
- across the split, with one value in each half.

Only one pair crosses: the last value of the left half and the first value of the right half. Call it the crossing pair. Each half counts its own pairs by the same method, so all that is left for us is to add the difference of the crossing pair.

The picture below runs this on the third example. Watch the arrows: each split adds exactly one, for its crossing pair.

<figure data-figure="split-and-add"></figure>

Solving smaller parts of a question and combining their answers is called divide and conquer.

### Why it's correct

Two neighbours start in the same range. The splitting goes on until every range holds one value, so at some split the two are separated. At that split they are the crossing pair, and we count them. After it, no range holds both, so they can't be counted again.

A range of one value has no pair, so it returns 0. That also covers `lo` equal to `hi` at the very start. When a range has an odd number of values, the left half takes one more. Nothing else changes.

The picture below leaves the crossing pair out, on the test `pair-only`. Neither half can see both values.

<figure data-figure="crossing-left-out"></figure>

That version returns 0 for every list, because each pair is the crossing pair of some split. The second example hides the mistake, since its answer really is 0.

Two more slips to watch for:

- **Counting the wrong pair.** The crossing pair is `mid` and `mid + 1`. With `mid - 1` and `mid`, the first split of the first example adds 8, not 7. At index 0, `mid - 1` is not even in the list.
- **Starting the right half at `mid`.** On two values, the right half is then the whole range again, and the calls never end.

### Cost

A range of `n` values is split `n - 1` times, once for each pair. Each split does a fixed amount of work, so the time is O(n), the same as the loop.

Each half is about half as long as its range. So at most about log₂ n calls wait at once, which is O(log n) space. For 100,000 values that is about 17. A recursion that takes one value off the front each time would have 100,000 calls waiting, and many languages would run out of stack.
