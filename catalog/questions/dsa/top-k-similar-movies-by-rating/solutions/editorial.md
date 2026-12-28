## Walk outward from the target

A movie can be similar to the target without being paired with it. Sorting by rating is the easy part. The hard part is knowing which movies to sort.

The obvious start is to read the pairs and keep every movie paired with the target. The picture below tries that on the fourth example, where the target is movie 3. Watch the last pair.

<figure data-figure="direct"></figure>

Movies 6 and 0 are better than both movies it kept. They are similar to movie 3 only through movie 5, so reading its own pairs never finds them.

We could read all the pairs again, and keep any movie paired with one we already kept. Repeating that until nothing changes gives the right movies. But one long chain may add only one movie per reading. With `n` movies and `m` pairs, that is O(n × m) time, up to 10 billion steps.

Each reading goes over the same pairs again. A movie's links never change, so following them once is enough. **The similar movies are exactly those we can reach from the target by following links.**

So first build a list for each movie of the movies linked to it. Then mark the target and put it on a stack. Take a movie off, and look at each movie linked to it. If one is not marked, mark it, add it to the similar movies, and put it on the stack. Stop when the stack is empty.

The picture below runs this. Watch for links that lead back to a marked movie: those are skipped.

<figure data-figure="walk"></figure>

Following links this way, with a stack, is called depth-first search. With a queue it would be breadth-first search. Either one finds the same movies, only in another order.

That order doesn't matter, because we now sort. The higher rating goes first, and the smaller number goes first in a tie. The picture below sorts the movies found and keeps the first `k`.

<figure data-figure="rank"></figure>

### Why nothing is missed

Suppose a similar movie was never marked. Follow the chain to it from the target. Somewhere along it, a marked movie links to an unmarked one. But we followed every link of every marked movie, so we would have marked that one too.

Nothing extra gets in either. Each movie we add is linked to one already marked, so a chain joins it to the target.

### Where near-misses break

- Mark the target before the walk starts. Otherwise a link leads back to it, and it joins its own answer. On `four-cycle` that returns `[3, 2, 1, 0]`, but movie 2 is the target.
- Don't stop once `k` movies are found. The best one may be at the end of a chain. On `unsorted-chain`, the first three found include movie 3, rated 1, and miss movie 1, rated 3.
- Sort by number as well as rating. On `zero-ties` every rating is 0, so the numbers alone decide the order.

### Cost

Building the lists reads each pair once. The walk takes each movie off the stack at most once, and looks at each link at most twice, once from each end. That is O(n + m) time. Sorting up to `n` movies adds O(n log n), so the total is O(n log n + m).

The link lists take O(n + m) space. The marks, the stack and the movies found add O(n).
