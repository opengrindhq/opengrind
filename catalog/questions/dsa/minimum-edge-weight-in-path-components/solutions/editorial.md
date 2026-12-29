## Follow each chain from its start

The roads come in no useful order. One route's roads can be scattered all over the list, and nothing says where a route begins.

The simplest way is to search. Stand at a stop, look through the whole list for the road that leaves it, move on, and search again. With 100,000 stops, each move may read 100,000 roads. That is up to 10 billion looks, which is O(n²) time. It is slow because the same list is read again for every move.

### Store each road once

At most one road leaves a stop. So one slot per stop is enough to hold where its road goes, and one more holds the toll. We read the list once and fill three lists:

- `nxt`: the stop this stop's road goes to, or -1 when no road leaves.
- `wt`: the toll on that road.
- `has_in`: whether a road arrives at this stop.

The picture below reads the four roads of the last example. Watch the three cells each road fills.

<figure data-figure="record"></figure>

### Find where each route begins

Every stop on a route has a road arriving, except the first one. That single fact finds the beginnings: **a route begins at a stop with a road out and no road in.**

The picture below tries every stop. Only two pass both checks. The others are skipped for one of three reasons: the route began earlier, the route ends there, or the stop has no roads at all.

<figure data-figure="beginnings"></figure>

### Walk to the end

From a beginning there is never a choice, because each stop has at most one road out. Follow `nxt` until it is -1. Don't test the toll to see if a road is there: a real road can have toll 0. On the way, `low` keeps the lowest toll paid so far. When the walk stops, we have all three parts of the report.

The picture below shows both walks. Watch `low` on the second route: it drops at the second road, then stays.

<figure data-figure="walk"></figure>

Following one line of edges to its end is the simplest case of depth-first search, or DFS: there is never a second branch to come back for. The number of edges arriving at a node is its in-degree, so the beginnings are the nodes with in-degree 0 and an edge out.

### Why it's correct

Two routes can't share a stop, since that stop would need two roads in or two roads out. A route never loops, so each one has exactly one beginning, and we try every stop. So each route is walked once, from its true beginning, over all its roads.

The stops are tried from 0 up, so the reports come out sorted by `begin`. No sort is needed.

The lowest toll can sit on any road. Taking the first road's toll fails on tolls 7, 2 and 6: it reports 7, but the answer is 2.

### Cost

Reading the roads takes one step each. Trying the stops takes one check each. Each road is walked once, because only its own route's beginning leads to it. Together that is O(n) time. The three lists have one slot per stop, so the space is O(n).
