## Try every h

The answer `h` appears twice in its own rule. It is a number of papers and also a number of citations. Raise `h`, and we need more papers, while the number that qualify can only drop.

Checking one `h` is easy: count the papers with at least `h` citations, and see if there are `h` of them. How high can `h` go? With `n` papers it can't pass `n`, because a larger `h` would need more papers than there are.

So try `n` first, then one less each time. The first `h` that passes is the largest. The picture below does this for `citations = [9, 2, 0, 5, 3, 8]`. Watch the orange line drop until enough papers reach it.

<figure data-figure="try-each"></figure>

This is correct, and an `h` of 0 always passes, so the search always ends. But every try reads the whole list again. With `n` papers there may be `n + 1` tries, so it takes O(n²) time and O(1) space. For 5,000 papers that is up to 25 million reads.

## Sort, then scan

Much of that counting is repeated. Put the papers in order, most cited first, and a paper's position says how many papers have at least as many citations.

Number the positions from 1. If the paper at position `p` has at least `p` citations, so do all the papers before it. That makes `p` papers with `p` or more, so `h = p` works. If it has fewer than `p`, only the papers before it can reach `p`, and there are not enough.

In the picture below, the orange line is as high as the position. Watch it climb while the columns fall, until a column is too short to reach it.

<figure data-figure="ranked-scan"></figure>

Positions rise by one at each step while the counts never rise. So once a position fails, every later one fails too. The last position that works is the answer.

Sorting takes O(n log n) time, and the sorted copy takes O(n) space.

## Count into buckets

Sorting puts every paper in its exact place. We only need to know how many papers reach each `h`, and `h` is never more than `n`.

So a paper with more than `n` citations can count as having exactly `n`. It passes every `h` we will try either way. Now only the counts from 0 to `n` are left. Make one bucket for each, and let it hold how many papers have that count. In the picture below, watch where 9 and 8 go.

<figure data-figure="fill"></figure>

Using a count as a position like this is the idea behind counting sort.

Now walk `h` down from `n`, as in the first approach. A paper that reached the last `h` also reaches this one. The only new papers are those with exactly `h` citations, and they sit in bucket `h`. Add that bucket to a running total, and stop when the total is at least `h`.

<figure data-figure="walk-down"></figure>

The same four tries fail and pass as in the first approach. This time each one reads a single bucket, not the whole list.

### Why nothing is missed

The total at `h` covers buckets `h` to `n`, which hold every paper with at least `h` citations and no others. We go from the largest `h` down, so the first one that passes is the largest.

The top bucket must be `n`, not `n - 1`. On `citations = [7, 7, 7]`, a top bucket of 2 never tries 3, and the program returns 2. The right answer is 3.

The answer also need not be one of the counts. On `citations = [5, 5, 0]`, two papers have at least 2 citations, so the answer is 2. Trying only 5 and 0 returns 0.

### Cost

Filling the buckets reads each paper once. The walk reads at most `n + 1` buckets. Together that is O(n) time. The buckets take O(n) space.
