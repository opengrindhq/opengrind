## Roads and hospitals as one cheapest network

There are two things to buy, and each changes the worth of the other. A road is useful only if a hospital waits somewhere along it. A hospital is wasted if a cheap road leads to another one.

We could try every set of roads, count the groups of cities it leaves, and open one hospital in each group. That is correct, but every road is a yes or a no. Just 30 roads already make about a billion sets.

### Why roads can't go first

It is tempting to plan the roads alone: join everything as cheaply as possible, then open one hospital in each group. The picture below tries it. Watch the last road.

<figure data-figure="roads-first"></figure>

That road costs more than the hospital it saves. So roads and hospitals must compete for the same money, in one list.

### Make a hospital a line

A road joins two cities, but a hospital sits inside one. To compare them, give the hospital a second end. **Add one imaginary box, the hub, and draw each hospital as a line from its city to the hub.** Every such line costs `hospital_cost`.

<figure data-figure="hub"></figure>

A city reaches a hospital exactly when chosen lines link it to the hub. So we need the cheapest lines that link all the boxes. That is a minimum spanning tree.

### Choose the cheapest line that joins two groups

A group is a set of boxes linked by the lines chosen so far. A line inside one group is useless, because its two ends are linked already. A line between two groups is useful, and the cheapest of those is always safe to choose.

Why safe? Take any full plan that keeps our lines so far but skips this one. The picture below adds our line and takes another away.

<figure data-figure="swap"></figure>

The plan still links every box, and it never costs more. So some cheapest plan contains our line, and this holds at every step.

Groups only grow, so a useless line stays useless. We can sort all the lines by cost and read each one once. This is Kruskal's algorithm.

### The whole walk

We need a quick way to ask whether two boxes are in one group. Each box points at a parent in its group. A box that is its own parent is a root, and the root names the group.

- **Two different roots:** choose the line, and point one root at the other.
- **The same root:** skip the line.

This is called union-find. The picture below runs it. Watch the lines that cost 6: two hospitals are chosen and two are skipped.

<figure data-figure="cheapest-first"></figure>

The road from city 2 to city 3, which cost too much before, is now skipped. By the time we read it, city 3 has its own hospital.

There is always an answer, because every city has a line to the hub. A road that costs the same as a hospital may go before or after it: the total is the same.

The hub is a box too, so the parents need `cities + 1` places. With only `cities` places, the code fails on `example-3`, where one city and the hub make two boxes.

### Cost

Let `n` be the cities and `m` all the lines, which is the roads plus `n` hospitals. Sorting them takes O(m log m) time.

Each line then costs two walks up to a root. On the way, each box passed is pointed at its grandparent, so later walks stay short. The sort sets the total. The lines and parents take O(n + m) space.
