## Scan every road for each join

A cheap road is not always worth building. If its two cities are already linked, it adds cost and reaches nobody new.

So think in groups. A group is a set of cities linked by the roads built so far. At the start every city is alone in its group. A road is useful only when it joins two different groups.

The simplest method follows from that. Scan every road, and find the cheapest one that joins two groups. Build it, merge the two groups, and scan again. If a scan finds no such road while several groups remain, the answer is -1.

The picture below runs this on the fourth example. Every city has a label that names its group. Watch two labels become one at each step, and watch which roads that rules out.

<figure data-figure="scan"></figure>

It is correct, for a reason we prove in the next part. But each join reads every road again, even the ones ruled out. With `m` roads and up to `n - 1` joins, that is O(n × m) time. For 1,000 cities and 200,000 roads it is about 200 million checks. The group labels take O(n) space.

## Sort the roads, then add those that join groups

The scans repeat the same work. Once a road lies inside a group, it stays inside, because groups only grow. So no road ever needs a second look. **Sort the roads by cost and walk them once: build each road that joins two groups, and skip the rest.** This is Kruskal's algorithm.

### Why the cheapest join is safe

Could the cheapest join be a mistake that costs more later? The picture below answers that. Take a full plan that includes the roads built so far, but not the cheapest road that joins two groups.

<figure data-figure="swap"></figure>

The swap links every city and costs no more. So some cheapest plan always contains the road we build. That holds at every step, so the finished set is a cheapest plan too.

### Telling groups apart quickly

For each road we ask one question: are its two cities in the same group? Relabelling a whole group at each join is slow. Instead, each city points at a parent in its group. A city that is its own parent is a root, and it names the group.

- **Two different roots:** two groups. Build the road, and point one root at the other.
- **The same root:** one group. Skip the road.

This structure is called union-find. The picture below runs the whole walk on the same example. Watch the road of cost 40: it comes before the road of cost 60, but it is skipped.

<figure data-figure="cheapest-first"></figure>

Each road built turns two groups into one. So `n` cities need exactly `n - 1` roads, and after that many the walk can stop. If it runs out of roads first, some city can't be reached, and the answer is -1. That happens in the second example, where no road goes to city 3.

Adding up the `n - 1` cheapest roads looks close, but it ignores groups. On `trap-cheap-cycle` the three cheapest roads form a loop and city 4 is left out. That code returns 3, and the answer is 12.

### Cost

Sorting `m` roads takes O(m log m) time. Each road then costs two walks up to a root. On the way up, the code points each city it passes at its grandparent, which keeps later walks short. So the sort is the slowest part, and the total is O(m log m). The sorted roads and the parents take O(n + m) space.
