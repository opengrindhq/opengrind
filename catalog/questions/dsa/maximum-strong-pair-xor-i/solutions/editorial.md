## Check every pair

Two things decide the answer: which pairs count, and which of those has the largest XOR. A large XOR is worth nothing if its two numbers are too far apart.

XOR works on binary digits. The picture below shows 3 and 6, and the digits where they differ.

<figure data-figure="xor-digits"></figure>

Notice that the XOR is not the sum or the gap. You can't tell from the size of two numbers how large their XOR will be. So the simplest plan is to test every pair.

For each pair, work out the gap and the smaller number. If the gap is at most the smaller number, the pair is close, and its XOR may become the new best. Start the best at 0, because every number is close to itself and gives 0.

The picture below runs this on the first example. Each step fills one cell of the grid. Watch 2 and 6: their XOR is larger than the best so far, but they are 4 apart, so it can't count.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the answer is right. With `n` numbers there are n² cells, so this takes O(n²) time and O(1) space. For 50 numbers that is 2,500 tests, which is fast enough.

But the grid shows waste. Each pair is tested twice, once each way round. We also test numbers that are far too large to be close.

## Sort, then stop at the double

Take `x` as the smaller number of a pair. A close partner is at most `x` further up, so it is at most `2x`. The closeness test becomes one question: is the larger number past the double?

<figure data-figure="reach"></figure>

Now sort the numbers. For each `x`, walk up through the numbers after it. While they are at most `2x`, take the XOR. At the first one past `2x`, stop: every later number is at least as large, so it is past the double too.

The picture below runs this on the fourth example. The shaded stretch of the line is where a close partner of `x` can be. Watch the crossed cells: each stop rules out the rest of a row.

<figure data-figure="stop-at-double"></figure>

Half of the ten pairs are crossed out. One of them is 2 and 12, whose XOR is 14. That is larger than the answer, 10, but the pair isn't close.

### Why nothing is missed

Every pair of two places has a smaller number and a larger one, or two equal ones. We meet it once, when `x` is the one that comes first in sorted order. We skip it only when the other is past `2x`, so only pairs that aren't close are lost. A number with itself gives 0, and the best already starts there.

Two slips break this:

- **Stopping without sorting.** The `break` is only safe when later numbers are at least as large. On `nums = [100, 1, 100, 50, 99]`, the unsorted version pairs 100 with the later 1 and returns 101. The answer is 86.
- **Stopping at the double itself.** A gap equal to the smaller number is allowed. On `nums = [1, 2, 4, 8, 16, 32, 64]` every close pair is a number and its double. Stopping at `y >= limit` returns 0, but the answer is 96.

### Cost

Sorting takes O(n log n) time. The walk depends on the numbers. When all of them lie within a double of the smallest, nothing is skipped, and there are n(n − 1)/2 pairs. So the worst case is still O(n²) time, with fewer than half of the first version's n² tests. The sorted copy takes O(n) space.

For a list of 50 numbers, either version is a good answer. For tens of thousands of numbers, n² is too slow. There we would keep only the numbers within reach of the current one in a binary trie, a tree that branches on each binary digit. It finds the best XOR partner in one step per digit.
