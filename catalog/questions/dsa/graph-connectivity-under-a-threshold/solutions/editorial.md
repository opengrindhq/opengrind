## Join multiples of each usable divisor

Two cities can be linked with no road between them. So a query can't be answered from its two numbers alone.

### Why one check per query fails

The tempting shortcut finds the largest divisor the two cities share, their greatest common divisor. If it is above the threshold, say true. The picture below tries this on the fourth example. Watch the last query.

<figure data-figure="direct-only"></figure>

Cities 8 and 9 have no road, but both have one to 12. We need whole groups of linked cities, not single roads.

### Find the groups without comparing pairs

The direct way to build the groups is to test every pair of cities and join the two when they have a road. With 10,000 cities that is about 50 million tests, and each one works out a greatest common divisor. That is too slow.

Look at the divisors instead. **A road exists only when both cities are multiples of some `z` above the threshold.** The city `z` is itself one of those multiples. So join `z` to each of its other multiples, `2z`, `3z` and so on, and they all end up in one group.

The picture below does this for the same 12 cities. Watch column 12: it is tinted in more than one row.

<figure data-figure="multiples"></figure>

City 12 is a multiple of 3 and of 4, so it ties their two groups together. That is the chain from 8 to 9.

### Keep the groups

Give each city a **parent**, at first itself. A city that is its own parent is a **root**, and it stands for its group. To find a city's root, follow parents until they end. To join two cities, find both roots and point one at the other. This is called union-find.

The picture below makes the same joins, drawn as the code stores them. Watch what moves when 12 is joined for the second time.

<figure data-figure="roots"></figure>

### Answer the queries

Two cities are linked exactly when they have the same root. Each query is two short walks up.

<figure data-figure="answers"></figure>

### Why it's correct

If two cities have a road, some `z` above the threshold divides both. Both are in the group of `z`, so they have the same root. A chain of roads then keeps every city along it in one group.

The other way round, each join is between `z` and a multiple of `z`. Those two share the divisor `z`, so they have a road. No join ever links cities that the roads don't.

### Near misses

- **Starting at the threshold.** The divisor must be greater than it, so start at `threshold + 1`. On `half-threshold-pair`, starting at 25 joins 25 and 50, and the second query wrongly returns true.
- **Pointing the city instead of its root.** On `chain-through-fifteen`, 15 is joined to 3, then to 5. Moving only 15 leaves 3 and 6 behind, so 6 and 10 look apart.
- **Leaving out the divisor 1.** With threshold 0 it counts, and it joins every city. On `two-cities-open`, skipping it returns false.

### Cost

The city `z` has about `n / z` multiples. Adding that up for every `z` gives about `n log n` joins. For 10,000 cities and threshold 0, that is 83,668 joins, against 50 million pairs.

Each join or query walks up to two roots. On the way, the code points cities it passes at their grandparent, so later walks are shorter. This is called path halving. With `q` queries, the time is O((n log n + q) log n) at worst, and close to O(n log n + q) in practice.

The parents take O(n) space, besides the answers.
