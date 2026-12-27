## Follow every chance, second by second

The frog chooses at random, so we can't say where it will be. We can say how likely it is to be on each vertex.

At second 0 all the chance, 1, is on vertex 1. Each second, a vertex splits its chance equally over the neighbours the frog can jump to. In a tree, every visited vertex is behind the frog. So it can jump to every neighbour except the one it came from.

A vertex with no such neighbour is a **dead end**. A frog there stays, so the vertex keeps its chance.

The picture below runs the fourth example, where `target` is 7 and `t` is 5. Watch vertices 4 and 5 once the frog can be there.

<figure data-figure="every-second"></figure>

This is correct, because it follows the frog's rules exactly. Each second looks at every vertex and its edges, so it takes O(n × t) time and O(n) space.

That is fast enough here. But it works out a chance for every vertex, and we return only one of them.

## Walk the path to the target

Each vertex gets its chance from one place, the vertex the frog came from. So **only the route from vertex 1 to the target can bring any chance to it.**

First we find that route. A depth-first search from vertex 1 follows each branch as far as it goes. On the way it notes each vertex's parent, the vertex it was reached from. Then we climb from the target, parent by parent.

<figure data-figure="climb"></figure>

The number of steps on the route, `dist`, is also the second at which the frog gets there. If `dist` is more than `t`, it can't arrive in time, and the answer is 0.

Now go down the route with one chance, starting at 1. At each vertex before the target, divide it by the number of ways on. That number is the vertex's neighbours minus its parent. Vertex 1 has no parent, so all of its neighbours count.

<figure data-figure="share-down"></figure>

The answer is the same 0.25, from three divisions.

### Arriving early

In that example the frog arrived two seconds early, and the target was a dead end. So it was still there when time ran out.

The second example also arrives early, but its target has a way on.

<figure data-figure="cannot-stay"></figure>

So the chance counts in two cases: the frog arrives exactly at second `t`, or it arrives early at a dead end. Otherwise the answer is 0.

### Why it's correct

There is one route to the target, so the frog reaches it only by making the right choice at every vertex on the way. A choice among `k` neighbours is right with chance `1 / k`, which is why we divide. After that nothing is random: the frog stays at a dead end, and leaves any other vertex for good.

### Near misses

**Counting only an arrival at exactly second `t`.** On `leaf-stays` the frog reaches the target at second 1 and stays until second 4. This mistake returns 0, but the answer is 0.5.

**Counting the parent as a way on.** On `forked-deep-leaf` this gives 0.125, but the answer is 0.5.

**Calling a vertex with one neighbour a dead end.** Vertex 1 can have a single neighbour and still a way on. On `start-is-target` this returns 1, but the answer is 0.

### Cost

The search looks at each edge twice, and the route has at most `n` vertices. That is O(n) time, however large `t` is. The neighbour lists, the parents and the route take O(n) space.
