## Sweep the indexes and take the furthest-reaching query when short

Each query can be removed or kept, and keeping one changes what the others are needed for.

Start by turning the question round. Removing as many queries as possible means keeping as few as possible.

An index with value 3 needs at least three kept queries over it, one for each step down to 0. More than three does no harm, because a query may leave an index alone. So the task is: keep the fewest queries, with every index covered at least `nums[i]` times.

You could try every group of queries and keep the smallest one that works. With `q` queries that is 2^q groups. Twenty queries already make about a million, and we may get 100,000.

### Which query to keep

Go through the indexes from left to right. Suppose the first index needs one query. Only queries that start there can cover it, so one of those has to be kept. The picture below compares them.

<figure data-figure="safest-pick"></figure>

The same holds at every later index. When an index is short, look at the queries that have started and still cover it. From here on, the one that reaches furthest covers everything the others do.

### The sweep

So walk the indexes in order, and do three things at each one:

1. Add the queries that start here to a pool.
2. Count how many chosen queries still cover this index.
3. While that is fewer than `nums[i]`, take the query in the pool that reaches furthest.

The picture below runs this on the fourth example. Watch index 4: both earlier picks have ended, so it needs two new ones.

<figure data-figure="sweep"></figure>

Two structures keep this quick. The pool is a max-heap of right ends, so the furthest one is always in front. The count is one running number, `active`. Taking a query adds 1 to it, and adds 1 to `ends` just after the query's right end. When the sweep gets there, it subtracts `ends[i]`. An array of changes like this is called a difference array.

### Why it's correct

Take any smallest set of queries that works, and find the sweep's first pick that isn't in it. The index was still short, so that set must hold another query from the pool that covers it. Swap that one for the sweep's pick, which reaches at least as far. Every index from here on keeps its cover, and the earlier ones were already covered by the sweep's own picks. The set is no larger, so the sweep never needs more queries than the best answer.

Taking the query that ends soonest breaks this. It feels thrifty, but it spends a pick on a query that helps nobody later. The picture below shows it on `nums = [1, 1]`.

<figure data-figure="soonest-first"></figure>

### When there is no answer

Queries stay in the pool after they end. The next picture skips the check for that, and counts a query that can't help.

<figure data-figure="ended-query"></figure>

So before taking a query, drop the ones in front whose right end is before `i`. If the pool runs out while the index is still short, every query that could cover it is already chosen. Nothing can fix that index, so return -1.

### Cost

Each query enters the heap once and leaves it at most once, and each move costs O(log q). Grouping the queries by start and walking the indexes is O(n + q). Together that is O(n + q log q) time. The heap, the groups and `ends` take O(n + q) space.

A large value costs nothing extra: each pass of the inner loop takes a query out of the pool, so there are at most `q` picks in total.
