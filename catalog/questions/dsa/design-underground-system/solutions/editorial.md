## Keep every trip and scan on each query

On check-in, remember the rider's station and time. On check-out, look up that rider, work out the duration, and store the finished trip with its two stations. To answer a query, walk every stored trip and average the ones that match the pair in the same direction.

This is correct, since every answer depends only on the finished trips. But the number of stored trips keeps growing, and each query walks all of them. Each query costs O(n) and the space is O(n). That is fine for a short history, but with up to 2 × 10⁴ calls most of the work is repeated scanning, so the totals approach below is the one to give.

## Running totals for each ordered pair

A query only ever asks about one ordered pair, so the individual trips never need to be kept. For each pair, keep two numbers: the sum of its trip durations, and how many trips it has had. A check-out adds its duration to the matching pair and adds one to the count. A query divides the sum by the count.

Take the trips from Quay to Summit in the second example, which take 3, 3 and 4. The sum is 10 and the count is 3, so the query returns 10 ÷ 3, about 3.33333. A trip from Summit to Quay has its own pair, so it never touches these numbers.

Each call does a fixed amount of work: a map lookup and a few additions or a division. That is O(1) time per call, and the space grows with the riders still tapped in and the pairs seen so far.
