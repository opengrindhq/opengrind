## Pair the two smallest, repeatedly

Every pair loses its larger value. You choose the pairs, so you choose what gets lost, and there are far too many ways to pair 20,000 numbers to try them all.

Look at the smallest number of all. Whichever partner it gets, it is the smaller one, so it always counts. Its partner is always lost.

So give it the partner that costs the least: the next smallest number. Then those two are out, and the same reasoning holds for the numbers left.

The picture below runs this on example 2. Watch the row of lost values: it takes the cheapest partner each time.

<figure data-figure="two-smallest"></figure>

### Why it's correct

Take any best pairing, and suppose the smallest value `a` is not paired with the next smallest, `b`. Say the pairs are `(a, x)` and `(b, y)`. They count `a + b`.

Swap the partners to get `(a, b)` and `(x, y)`. They count `a` plus the smaller of `x` and `y`. Neither of those is below `b`, so the total is no lower. This is called an **exchange argument**: change any best answer into ours without losing anything.

### Cost

Each of the `n` rounds scans the numbers that are left, twice. That is O(n²) time, about 200 million looks for 20,000 numbers. The copy of the list takes O(n) space.

## Sort, then take every other value

The slow part is finding the two smallest again and again. Sort the numbers once, and they are always the next two in line.

So the pairs are neighbours: positions 0 and 1, then 2 and 3, and so on. The smaller value of each pair sits at the even position. The answer is the sum of positions 0, 2, 4 and so on.

The picture below runs it on the same example. It makes the same three pairs, with no scanning.

<figure data-figure="neighbours"></figure>

Taking the choice that is best now, and never undoing it, is called a **greedy** algorithm.

### The traps

**Pairing the two ends.** It feels fair to give the smallest number the largest partner. But the smallest counts the same with anyone, so that throws the largest away. The picture below shows it going wrong on the same numbers.

<figure data-figure="ends"></figure>

It ends with -9, while neighbours give -4.

**Skipping the sort.** Taking every other value in the order given may count a value that should be lost. On `nums = [9, 7, 2, 8]` it adds 9 and 2 for 11, but 9 is the larger of its pair. The answer is 10.

**Starting at position 1.** That adds up the lost values instead of the counted ones.

### Cost

Sorting takes O(n log n) time, and the pass after it takes O(n). So the total is O(n log n) time. The sorted copy takes O(n) space.
