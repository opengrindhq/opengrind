## Try every kept set of edges

Some edges serve one traveller and some serve both. An edge that looks useless for Alice may be the only one Bob has. So we can't judge an edge by looking at one traveller.

The simplest way is to try every set of edges we could keep. For each set, check that Alice reaches every node with her edges, and that Bob does with his. The smallest set that works gives the answer: every edge outside it can go.

The picture below does this for two nodes and three edges. Compare the row that keeps Alice's own edge and Bob's own edge with the row that keeps only the shared one.

<figure data-figure="every-set"></figure>

This is correct, because a set is passed over only when one at least as small already works. But each edge doubles the number of sets. With `m` edges there are 2^m of them, and each check walks up to `m` edges. Thirty edges already make about a billion sets.

## Shared edges first, then each traveller's own

The small picture shows what matters. Linking the two nodes with own edges costs two edges, one for each traveller. A shared edge does both jobs for one. **So keep as many useful shared edges as possible, and use own edges only for the gaps they leave.**

Useful has an exact meaning here. Look at the edges kept so far. They split the nodes into groups, where nodes in one group can reach each other. An edge is useful to a traveller only if it joins two different groups. Otherwise it closes a loop, and can go.

Alice and Bob use different edges, so each needs a map with its own groups. The code walks the list twice. The first walk takes only shared edges, and adds each to both maps. The second walk takes own edges, and adds each to its owner's map.

The picture below runs this on the fourth example. Watch what one shared edge does to both maps.

<figure data-figure="both-first"></figure>

### Why it is correct

Every kept edge turns two groups into one. So each traveller needs exactly `n - 1` useful edges to end with one group. That makes `2(n - 1)` jobs in total. A shared edge does two of them, so the number of edges kept is `2(n - 1)` minus the shared edges kept.

The first walk keeps as many shared edges as can be useful. It stops only when every shared edge left would close a loop. The order inside that walk doesn't change how many are kept.

Taking own edges first breaks this. In the fourth example, Alice would keep 1–4 and 3–4. Then the shared edges 1–2 and 2–3 are still needed, and one more edge is kept than necessary. That code returns 1, and the answer is 2.

At the end, check both maps. If either still has more than one group, that traveller is stranded, and the answer is -1.

### Telling groups apart quickly

For each edge we ask one question: are `u` and `v` in the same group? Each node points at a parent in its group, and a node that is its own parent is the root. Follow parents up from both ends. Two different roots mean two groups, and pointing one root at the other joins them. This structure is called union-find. We keep one for Alice and one for Bob.

### Cost

Each edge costs at most two joins, and each join walks up to two roots. On the way up, the code points each node it passes at its grandparent, which keeps later walks short. The total is O(n + m log n) time at worst, and close to linear in practice. The two lists of parents take O(n) space.
