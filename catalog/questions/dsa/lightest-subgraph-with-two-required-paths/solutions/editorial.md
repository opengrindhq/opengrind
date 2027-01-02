## Relax every edge until nothing changes

The obvious plan is to find the cheapest route from each start and add the two costs. But the two routes can share edges, and a shared edge is paid for once. So a start may do better by leaving its own cheapest route to join the other one.

The picture below shows this on the first example. Apart, the two cheapest routes cost 13. Joined at node 3, they cost 10.

<figure data-figure="share"></figure>

So think about the node where the two routes first come together. For a node `v`, we need three costs:

- the cheapest route from `src1` to `v`,
- the cheapest route from `src2` to `v`,
- the cheapest route from `v` to `dest`.

Their sum is the best we can do by joining at `v`. We don't know which node is right, so we try every one and keep the lowest sum.

What is left is finding those costs. The simplest way starts with cost 0 at the start node and no cost anywhere else. Sweep over the whole list of edges. Where the cost at an edge's start plus its weight is less than the cost at its end, lower that end. This is called relaxing the edge. Repeat until a sweep changes nothing. This method is known as Bellman-Ford.

Watch the first search below. The edges are listed in an unlucky order, so each sweep moves the costs only one node further.

<figure data-figure="sweeps"></figure>

A long chain in a bad order can need close to `n` sweeps, each over all `E` edges. That is O(n × E) time. With 100,000 of each it is far too slow. The space is O(n) for the costs.

## Three cheapest-route searches and a meeting node

The join idea stays. We only need to find the three lists of costs faster.

Weights are positive, so a route only gets dearer as it grows. Take the cheapest node still waiting: any other way to it passes through a node that costs at least as much. Its cost is final, and its edges need reading only once. This is Dijkstra's algorithm, with a heap to hand us the cheapest node.

Two searches give the costs from `src1` and from `src2`. The third list runs the other way: the cost from every node to `dest`. A search from each node would be far too many. Instead, turn every edge round and search once from `dest`. A route out of `dest` on the turned edges is a route into `dest` on the real ones.

<figure data-figure="three-searches"></figure>

Now add the three costs at every node. Watch the green total: it is the best place to join so far.

<figure data-figure="meet"></figure>

### Why nothing is missed

Take the best set of edges. Inside it, follow a route from each start to `dest`, and let `v` be the first node on `src1`'s route that `src2`'s route also visits. The parts before `v` share no edge, and both starts can finish along `src2`'s route from `v`. So this set costs at least the three cheapest costs at `v`.

The other way round, the three cheapest routes at any node make a set that works. If two of them overlap, the set costs even less than the sum, so no sum is ever too low. The lowest sum is therefore the answer.

The sum at `dest` covers two routes that share nothing. The sum at a start covers one start lying on the other's route, as in the second example.

Direction matters in the third search. On `reverse-trap`, searching from `dest` along the real edges returns 12, but the answer is 7.

### Cost

There are three searches, each reading every edge once. Each edge adds at most one heap entry, so this takes O(n + E log E) time. The two edge lists, the heap and the costs take O(n + E) space. Costs can pass the 32-bit limit, so use 64-bit sums.
