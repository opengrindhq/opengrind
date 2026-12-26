## Stretch each number by scanning

An array of n numbers has n(n + 1)/2 blocks. For 100,000 numbers that is about 5 billion, too many to list. But a block matters only for its winner. So count how many blocks each number wins.

### Prime scores first

The winner depends on prime scores, so work those out once. Go through the numbers from 2 up. When a number is prime, add one to the count of each of its multiples. This is a sieve. The picture below runs it for the first example.

<figure data-figure="count-primes"></figure>

### Count the blocks a number wins

**A number keeps winning while its block grows, until the block takes in something that beats it.** On the left, an equal or higher prime score beats it, because a tie goes to the leftmost. On the right, only a higher one does.

So each number has a fixed set of starts and a fixed set of ends. Any of those starts goes with any of those ends, so it wins `starts × ends` blocks. Watch the grid fill for the second example.

<figure data-figure="widen"></figure>

No block is missed and none is counted twice. Each block has exactly one leftmost highest prime score, and that number can stretch over the whole block.

### Spend the operations

Each operation multiplies the score by one number. If a larger number still has an unused block, swapping it in for a smaller one never lowers the score. So use the largest numbers first.

<figure data-figure="spend"></figure>

On `nums = [5, 7]` with `k = 3`, the 7 wins only itself. It is used once, and the 5 takes the other two operations: 7 × 5 × 5 = 175.

Compare the original numbers, never scores after the modulo. A number may be used up to a billion times, so use a fast power, which squares its way up in about 30 rounds.

### Cost

When all prime scores tie, every number scans to the end of the array. That is O(n²) time, too slow for 100,000 numbers.

## Find every stop in one pass each way

The scans keep passing over the same numbers. **Once a number is beaten by a later one with a higher prime score, it can never stop anything further on.** The later one is higher and closer, so it stops everything the beaten one would.

So keep a stack of the numbers that could still stop a later one. When a number arrives, pop every lower prime score. The top that is left is its left stop.

<figure data-figure="left-stops"></figure>

The right stops are the same walk from the other end, with one change. A tie on the right does not stop a number, so equal prime scores are popped too.

<figure data-figure="right-stops"></figure>

On this stack, prime scores only ever fall or stay level from bottom to top. That is why it is called a monotonic stack.

The two stops give the counts. A number has `index − left stop` starts and `right stop − index` ends. With no stop, the left stop is −1 and the right stop is n, one past the last index. Multiply the two counts, and spend the operations as before.

### Ties must stop one side only

The version below lets a tie stop both sides.

<figure data-figure="tie-lost"></figure>

If a tie stopped neither side, two numbers would both claim the same block. On `[5, 7]` with `k = 3` that gives 245 instead of 175.

### Cost

Each number is pushed once and popped at most once in each pass, so the stops take O(n) time. Sorting takes O(n log n), and the sieve O(M log log M), where M is the largest value. The space is O(n + M).
