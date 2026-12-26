## Join the shared roads first

A type 3 road serves both kinds of vehicle, so it's worth more than the others. The hard part is saying how much more.

The simplest method tries every set of roads to remove, and checks each time that both kinds still reach every city. With `m` roads there are 2^m sets. At 40 roads that's already about a trillion, and there can be 100,000 roads.

### What one kind needs

Forget one kind of vehicle for a moment. Start with no roads: `n` cities, each alone in its own group. A group is a set of cities linked by roads. A road between two groups joins them. A road inside a group closes a loop and reaches nothing new.

So each kind needs exactly `n - 1` useful roads to end with one group. Such a set of roads is called a spanning tree.

It's tempting to add up both kinds and stop there. The picture below does that on four cities where every road is type 3.

<figure data-figure="two-full-trees"></figure>

### One road, two jobs

**A type 3 road that joins two groups does two jobs, so every one we keep saves a road.** The code draws three maps in one pass: type 3 roads alone, the two-wheelers' roads, and the four-wheelers' roads. Watch how many maps each road lands on.

<figure data-figure="one-road-two-maps"></figure>

### Why type 3 roads go first

Could skipping a useful type 3 road ever be better? Take any plan that works but skipped one, and add it.

<figure data-figure="swap"></figure>

The swap works on any such plan. So a best plan keeps as many type 3 roads as it can, up to the point where another would close a loop of type 3 roads.

Keeping them never blocks a kind of vehicle. If its full map is one group, its own roads can always join the groups that are left.

### Count, don't choose

We only need the number of roads, not the roads themselves. If the type 3 roads leave `apart` groups, then `n - apart` of them did useful work.

<figure data-figure="count"></figure>

The road list can come in any order. The type 3 roads have a map of their own, and the number of groups on it doesn't depend on the order.

### When the answer is -1

The sum is only true if both kinds can reach every city. So first count the groups on each kind's map. If either has more than one, return `-1`.

<figure data-figure="cut-off"></figure>

Without this check the sum still prints a number. On this test, `unreachable-path`, it gives -2.

### Keeping the groups

Each map stores a parent for each city. A city that is its own parent is a root, and it names its group. To add a road, find the root of each end and point one at the other. If the roots already match, nothing changes. The number of groups is the number of roots. This structure is called union-find.

### Cost

Each of the `m` roads costs a few walks up to a root. On the way, the code points each city it passes at its grandparent, which keeps later walks short. That is O(m log n) time in the worst case, and close to one step per road in practice. The three maps take O(n) space.
