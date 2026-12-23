## Let each worker set the rate

A worker with a low wage isn't always cheap. Hire them beside someone who asks a lot for little quality, and their pay goes up too.

Pay is proportional to quality, so the whole group shares one rate: the pay for each unit of quality. A worker accepts a rate of at least `wage / quality`. The group's rate must therefore reach the highest rate among its members.

That gives a simple search. Let each worker set the rate in turn. Everyone whose own rate is no higher accepts it. At a fixed rate, pay depends only on quality, so hire the `k` smallest qualities. The group costs the rate times their total quality.

The picture below draws each worker as a dot, with quality across and rate up. Workers inside the blue accept the rate. Watch the green dots: they are always the ones furthest left in the blue.

<figure data-figure="each-rate"></figure>

One step looks odd. At rate 3, worker 1 sets the rate but isn't hired. That pair would accept less, so 45 is more than they need. It does no harm, because their own rate gets a turn too.

This is correct, because the best group's highest rate is one of the rates tried. But every turn collects and sorts the workers again. That is O(n² log n) time and O(n) space, which is too slow for 10,000 workers.

## Raise the rate and keep a max-heap

Most of that work is repeated. When the rate rises to the next worker's, everyone who accepted before still accepts. Only one worker is new.

So sort the workers by rate, lowest first, and take them one at a time. Each new worker has the highest rate so far, so their rate suits everyone met before them. The only choice left is which `k` to keep.

Add the new worker's quality to the group and to its total. If that makes `k + 1`, the largest quality leaves. A max-heap, a structure that keeps its largest item in front, finds that one quickly. With `k` in the group, the cost is the current rate times the total.

Watch the blue rise in the picture below. The rate only goes up, but the total can fall when a large quality leaves.

<figure data-figure="rising-rate"></figure>

The cheapest group appears at the fourth step. Worker 2 has a higher rate, but a quality of only 1, and pushes out a 9. The cheapest cost falls from 30 to 28.

### Why nobody is dropped too early

A worker leaves only when `k` others who already accept the rate have qualities no larger. Those `k` accept every later rate too. So a later group never needs the one who left.

Two shortcuts break this. Stopping at the first `k` workers by rate misses a small quality that comes later. On `first-k-trap` it returns 30, but the answer is 18. Dropping the smallest quality keeps the expensive workers, and `min-heap-trap` catches it.

### Cost

Sorting takes O(n log n) time. Each worker then enters the heap once and leaves at most once, at O(log k) each. The total is O(n log n) time. The rates and the sorted order take O(n) space.
