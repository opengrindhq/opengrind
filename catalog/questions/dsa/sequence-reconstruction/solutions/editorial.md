## Rebuild the order, scanning for the next value

We already know that `nums` fits every list. The hard part is showing that nothing else does as well.

One case is quick. If some value of `nums` is in no list, leave it out. The rest is shorter and still fits every list, so return false.

Otherwise, forget `nums` and rebuild the order from the lists alone. Draw an arrow between each two neighbours inside a list, from the first to the second. A value is **free** once every value with an arrow into it is placed. Only a free value can come next.

Now go round by round. Look at every value left and find the free ones. If exactly one is free, it must come next. Place it and cross off its arrows. If two are free, either could come next, so there are two shortest sequences: return false.

The picture below does this on the fourth example. Watch the last column: each round looks at every value left to find just one.

<figure data-figure="rounds"></figure>

With `n` values, that is about n²/2 looks. Let `L` be the total length of the lists. The time is O(n² + L) and the space is O(n + L), which is too slow for 10,000 values.

## Check each neighbouring pair of nums

We don't have to rebuild anything. `nums` is given, so ask it directly: could two of its neighbours swap?

Take two neighbours, `a` then `b`. Nothing sits between them in `nums`, and every list follows the order of `nums`. So if a list has both, they stand side by side in it.

The picture below lines the lists up under `nums`. Watch the two tinted columns: a list that fills both fixes that pair.

<figure data-figure="neighbours"></figure>

If every pair of neighbours is fixed, the first comes before the second, the second before the third, and so on. Only `nums` does that.

If one pair is in no list, swap those two values. Every list still fits, so `nums` is not the only order. The next picture shows one.

<figure data-figure="swap"></figure>

Storing the lists' pairs in a hash set, a store that answers "is it here?" at once, makes each check constant work. That is O(n + L) time and space.

## Rebuild the order, keeping a queue of free values

This way also works when `nums` is not given. The scan was slow because it looked at every value again each round. But a value becomes free only when its last arrow is crossed off, so we can notice it right then.

Count the arrows into each value. A value whose count is zero is free, and goes in a queue, a waiting line. Taking a value lowers the counts its arrows point at. Any count that reaches zero puts its value in the queue.

Before taking a value, look at the queue. If it holds more than one, return false.

<figure data-figure="take"></figure>

This is a topological sort, built from counts by what is known as Kahn's algorithm. The one extra rule is that the queue may never hold two values. When it never does, every place had one choice. So there is only one order, and it must be `nums`, since `nums` fits every list.

### The trap

Checking for one free value at the start is not enough. In the picture below, only 1 can start. Then 2 and 3 become free together.

<figure data-figure="fork"></figure>

The other slip is a value that stands alone in its list. It has no arrow, so a graph built only from pairs misses it. With `nums = [1]` and `sequences = [[1]]`, the answer is true.

### Cost

Each value is taken once and each arrow is crossed off once. That is O(n + L) time. The arrows, counts and queue take O(n + L) space.
