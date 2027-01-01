## Check every pair with the least common multiple

Two values can be in one group with no edge between them. So we need the whole graph, not one pair at a time.

The simplest way is to build it from every pair. The least common multiple of `a` and `b` is `a / gcd(a, b) × b`, where `gcd` is their greatest common divisor. If it is at most `threshold`, the pair has an edge, and their groups become one.

The picture below walks the fourth example. Each step fills one cell of the grid.

<figure data-figure="every-pair"></figure>

8 and 3 need 24, so they have no edge. They are still in one group, because both have an edge to 4.

This is correct, because no pair is skipped. But 100,000 values make about 5 billion pairs, and each needs a greatest common divisor. That is O(n² log V) time, where V is the largest value, and O(n) space for the groups. It is far too slow.

## Join values through their shared multiples

Stop comparing values with each other. Ask instead which numbers each value divides.

**Two values have an edge exactly when they both divide some number up to the threshold.** Their least common multiple is the smallest number they both divide. If it fits, it is such a number. If they share any multiple up to the threshold, the least one fits too.

The picture below shows a pair that shares a multiple, then a pair that doesn't.

<figure data-figure="shared-multiple"></figure>

So let each value walk its own multiples: `value`, `2 × value` and so on, up to `threshold`. For each number `m`, remember the first value that reached it. Any later value that reaches `m` joins that first one.

Watch the columns in the picture below. A step can join groups only when it marks a column that already has a mark.

<figure data-figure="meet"></figure>

The edge between 6 and 4 is never used. Both join 3, 4 at 12 and 6 already at 6, and that puts them together. Joining the first value is enough, however many values share a multiple.

### Keep the groups

Give each entry a **parent**, at first itself. An entry that is its own parent is a **root**, and it stands for its group. To find a root, follow parents up. To join two entries, find both roots and point one at the other. This is called union-find.

The picture below makes the same joins, drawn as the code stores them. Watch what moves when 4 meets 3.

<figure data-figure="roots"></figure>

At the end, each group has one root, so the answer is the number of roots.

### Why it's correct

Take any edge. Both values divide their least common multiple, and it is at most the threshold. Both joined the first value there, so they are in one group.

The other way round, every join is between two values that divide the same `m`. Their least common multiple is at most `m`, so they really have an edge. No join links values that the graph doesn't.

### Near misses

- **Testing the product.** On `product-trap`, 4 and 6 multiply to 24, past the threshold of 12. Their least common multiple is 12, so they do have an edge.
- **Pointing the value instead of its root.** On `example-4`, moving only 4 under 3 leaves 8 behind. The count comes out as 3, not 2.
- **Leaving out values above the threshold.** They have no multiples to mark, but each is still a group. On `far-apart-values`, leaving them out returns 1, not 3.

### Cost

A value `v` marks about `threshold / v` numbers. The values are all different, so the worst case adds that up over 1, 2, 3 and so on. That gives about `threshold × log(threshold)` marks. For a threshold of 200,000 it is at most 2.5 million, against 5 billion pairs.

Each join also walks up to two roots. On the way, the code points entries at their grandparent, so later walks are shorter. This is called path halving. The time is O(threshold log² threshold + n) at worst, and close to O(threshold log threshold + n) in practice.

The parents and the first value at each number take O(n + threshold) space.
