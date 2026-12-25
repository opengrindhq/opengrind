## Read the whole list for each operation

One operation is easy: find the smallest number and multiply it. The catch is that the number you multiply grows. It may no longer be the smallest, so the next operation has to look again.

The direct way does exactly that. For each operation, read the list from left to right and remember the index of the smallest number so far. At the end of the list, multiply the number at that index.

Ties need care, because the rule wants the earlier index. We read from the left, so the earlier number is met first. It must only lose its place to a strictly smaller number, so the comparison is `<` and not `<=`.

The picture below runs this on the first example, `nums = [3, 1, 4]` with `k = 2` and `multiplier = 3`. Watch the second operation, where two 3s tie.

<figure data-figure="scan"></figure>

### Why it's correct

Every number is read in every operation, so no smaller one can be missed. Among equal numbers the first one read stays, and that is the lowest index.

### Where it goes wrong

**Looking only once.** The smallest number can change after each operation. On `nums = [3, 4]` with `k = 2` and `multiplier = 2`, the 3 becomes 6, and then the 4 is the smallest.

<figure data-figure="look-once"></figure>

**Letting a tie take over.** With `<=`, blue moves to the last of the equal numbers. On the third example, `nums = [5, 5, 5]`, this version multiplies from the wrong end.

<figure data-figure="later-tie"></figure>

### Cost

Each operation reads all `n` numbers, so the time is O(k · n). Here that is at most 10 × 100 = 1,000 reads, which is fast enough. Besides the returned list, the space is O(1).

## Keep the smallest in front

The scan reads the whole list again, though the last operation changed only one number. That waste is small here. It matters when the list is long and `k` is large.

An operation asks one question: which number is the smallest now? A **min-heap**, the usual way to build a priority queue, answers it without reading the rest. It keeps its smallest item in front, and takes one item out or in with O(log n) work.

A heap moves its items around, so a number alone would lose its place. We store pairs of `(number, index)` instead. Each operation takes the front pair out, multiplies its number, and puts it back with the same index. At the end, each pair writes its number to its own index.

In the picture below, watch where each index goes.

<figure data-figure="pairs"></figure>

### Why it's correct

Before every operation, the heap holds exactly one pair for each index, with the current number in it. So the front pair is the smallest number in the list. Pairs compare by number first and by index second, so a tie puts the earlier index in front. That is the pair the rule asks for.

When `multiplier` is 1, the same pair goes back unchanged each time, and the list stays as it was.

### Cost

Building the heap takes O(n) in Python. Each operation takes one pair out and puts one back, for O(log n). The total is O(n + k log n) time. The heap takes O(n) space.

The other three versions here add the pairs one by one and empty the heap at the end, which takes O(n log n) in place of O(n).
