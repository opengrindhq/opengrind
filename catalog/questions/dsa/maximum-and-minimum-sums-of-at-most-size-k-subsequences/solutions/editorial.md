## Build every subsequence

Each subsequence adds only two of its elements, the smallest and the largest. But there are far too many subsequences to look at one by one.

On a short list we can. Start at each element, then extend with each later element until `k` are taken. Carry the smallest and the largest along, and add them up each time.

The picture below does this for `[20, 50, 10, 30]` with `k = 3`. Each step builds one column of the grid. At the last step, look at the orange cells.

<figure data-figure="every-start"></figure>

The total is right, because every allowed subsequence is built exactly once. But 100,000 elements with `k = 70` give more subsequences than any computer can list. The time is O(n^k). The space is O(k), for the elements being extended.

The orange cells show the waste. They share the same smallest and largest, so they all add the same amount. We only need to know how many there are.

## Pair the smallest and largest, count the middle

The smallest and largest don't depend on the order of the list. So sort the values first. Now a subsequence is just a choice of elements, with its smallest first and its largest last.

Fix those two ends. Only elements between them can still join, and at most `r = k - 2` of them, because the ends use two places. Call the number of ways `ways[m]`, where `m` elements lie between.

Put one more element between the ends. Each old way can leave it out or take it, so the count doubles. But a way that already holds `r` is full and can't take it. Those full ways must be subtracted.

<figure data-figure="free-middle"></figure>

The full ways are the picks of exactly `r` from `m - 1` elements. That is the binomial coefficient `C(m - 1, r)`:

`ways[m] = 2 × ways[m - 1] - C(m - 1, r)`

There are still about 5 billion pairs of ends. So don't visit them. Ask one question for each value instead: how often is it the smallest, and how often the largest?

In the picture below, those are a row and a column of counts. Both hold `ways[0]`, `ways[1]` and so on, without a gap. So keep a running total of `ways`, called a prefix sum, and read each answer from it.

<figure data-figure="value-walk"></figure>

The value at index `i` has `n - 1 - i` values after it and `i` before it. So we read the running totals at `n - 2 - i` and `i - 1`. Four values took four steps, and no pair was visited alone.

### Why it's correct

Every subsequence of two or more elements has one first and one last position in the sorted order. It is counted once in the row of its smallest and once in the column of its largest. Equal values cause no trouble, because their positions still differ. An element alone is both, so it counts twice.

When `k` is 1, no pair is allowed. Then every `ways` is 0 and only the single elements are left.

The near-miss is allowing `k - 1` elements in the middle. On `[1, 2, 3, 4]` with `k = 2` that lets in three-element subsequences and returns 70, but the answer is 50.

### Keeping the numbers small

The counts grow huge, so keep each one modulo `10^9 + 7`. Division doesn't work on remainders, so `C` uses precomputed factorials and their modular inverses. In C++, Java and JavaScript a subtraction can leave a negative remainder, so add the modulus back.

### Cost

Sorting takes O(n log n) time. The factorials, the counts, the running totals and the walk are one pass each. So sorting decides the total. The sorted copy and those lists take O(n) space.
