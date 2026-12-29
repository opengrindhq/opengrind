## A search from each start city

A far city may sell a cheaper apple, but the roads there and back cost money. So from each city we have to weigh every apple price against its distance.

First, what does one trip cost? Take city 0 in the first example, buying in city 1. The picture below adds it up.

<figure data-figure="one-trip"></figure>

The same roads are used both ways. So each road is paid once going out and `k` times coming back, which is `k + 1` times its price. The apple is paid once. A trip from city `i` to city `j` costs:

`(k + 1) × distance(i, j) + apple_cost[j]`

The distance is the cheapest road route between the two cities. The simplest solution finds it from each start city to every other, prices every trip, and keeps the least. Finding the cheapest routes from one city is a job for Dijkstra's algorithm. The picture below runs this on the first example, one start city per step.

<figure data-figure="every-trip"></figure>

It is correct, because it prices every trip. A city that no road leads to is left out. But each search can visit all `n` cities and all `m` roads, and there are `n` searches. That is O(n × (n + m) log n) time. With 100,000 cities it is billions of steps, which is far too slow. The space is O(n + m).

## One shared spread from every apple

Look at the grid above. We filled 16 cells to use only 4 of them. The searches also repeat each other's work.

Think about the best trip from city 0. Either it buys at home, or it starts by crossing a road to a neighbour. From there, the best thing to do is whatever is best for that neighbour. So **a city's answer is its own apple price, or a neighbour's answer plus the round trip over the road between them.** The answers can be passed along the roads, and no city needs its own search.

Which answer is safe to pass on first? Give every city its own apple price as its first total. Now take the smallest total waiting. To beat it, that city would have to cross a road and use another waiting total. That total is no smaller, and the road only adds to it. So the smallest waiting total is final.

Pass it to the neighbours, let their totals fall if they can, and take the smallest again. The picture below runs this on the first example. Each road shows its round-trip price, 3 times its own. Watch city 2: it falls to 10 through city 1, then to 8 through city 3.

<figure data-figure="spread"></figure>

This is Dijkstra's algorithm once more, with one change. It starts from every city at once, each at its own apple price, so it is called multi-source Dijkstra. A min-heap, which hands back its smallest item quickly, holds the waiting totals. When a total falls we push the new one and leave the old one in the heap. The old one comes out later, larger than the city's final total, and is skipped.

### Why it is correct, and what breaks it

Each total is final when it is taken out, by the argument above. It needs no road to cost less than nothing, and here every `w` is at least 1. A city with no roads keeps its own apple price, so `no-roads` needs no special case.

The multiplier is the easy thing to get wrong. Charging each road `k` times forgets the trip out. On `return-only-trap` a road of price 1 leads to a free apple, with `k = 1`. The trip costs 1 out and 1 back, so the answer is 2, but that mistake returns 1.

### Cost

Each city is made final once, and each road is tried once from each end. So the heap gets at most `n + 2m` items, and each push or pop takes O(log n) time. That is O((n + m) log n) time in all. The road lists, the totals and the heap take O(n + m) space.
