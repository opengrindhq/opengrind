## Cut the string and look up every stretch

A rule may cover many letters, and one stretch may be changed several times. So it isn't clear which pieces of the string to change, or through which texts.

A first idea is to search over whole strings: apply any rule that fits, and always go on from the cheapest string reached. There can be far too many strings. It also breaks the rule about overlaps. The picture below shows it on `abcd` and `axyz`. Watch which positions each rule writes.

<figure data-figure="overlap"></figure>

The overlap rule is what makes the problem manageable. Two operations share all their positions or none. So the string splits into stretches side by side, and no stretch affects another. That leaves two smaller questions.

**What does one stretch cost?** It starts as one text, ends as another, and may pass through others. That is the cheapest chain of rules between two texts. The texts are the points, and each rule is a one-way arrow with a cost.

There are at most 200 different texts, so price every pair at once. Let each text take a turn as a stop, and keep any sum that is cheaper. This is Floyd-Warshall. In the picture below, watch the price of `bc` to `xy` when `pq` is the stop.

<figure data-figure="chains"></figure>

**Where do the cuts go?** Let `best[p]` be the least cost to put the first `p` letters right. The last stretch ends at `p` and starts at some earlier place, whose best cost is already known. This is dynamic programming.

From each start, a letter that already matches is free. Otherwise cut out a stretch of every rule length, in both strings. If both are rule texts, add the price of their chain.

<figure data-figure="cuts"></figure>

### Why nothing is missed

Every allowed set of operations is a row of stretches, each with its own chain. The scan tries every stretch that ends at a place, on top of the best cost at its start. So the best row is among those it compares. A box still at ∞ can't be reached, and if the last box is ∞, the answer is `-1`.

Pricing a stretch by a single rule breaks this. Say `a` must become `c`, and the rules are `a` to `b` and `b` to `c`, for 1 each. No single rule fits, but two in a row do it for 2.

### Cost

With `m` different texts, the chains take O(m³) time, about 8 million steps. The scan cuts one stretch per rule length from each start. If `T` is the total length of all rule texts, that is O(n · T) time at most. The prices and texts take O(m² + T) space, plus the `n + 1` boxes.

The slow part is the cutting. The stretches `bc` and `bcd` share a start, yet `b` and `c` are read again for the longer one. With 100 different lengths, that can mean reading about 25 million letters of each string.

## Cheapest chains, then a scan along the string

Stretches from the same start begin with the same letters. So read them all in one walk.

Put every rule text into a prefix tree, also called a trie. Each step down is one letter, and texts that begin alike share a path. From each start, walk `source` and `target` down the tree together. Where a text ends on both sides, look up the price of the chain between them.

If either walk has no way down, stop. No rule text begins with those letters, so no longer stretch can match either.

In the picture below, orange is the place of `source` in the tree and blue is the place of `target`.

<figure data-figure="walks"></figure>

The chains and the boxes are the same as before, so the answer is too. Only the way of finding the stretches has changed.

### Cost

The chains still take O(m³) time. Each start now reads at most `L` letters, where `L` is the longest rule text, so the scan is O(n · L). That is at most about 500,000 letters of each string. Building the tree adds O(T) time.

Space is O(m² + T) for the prices and the tree, plus `n + 1` boxes. The total can reach billions: 1,000 letters, each changed three times at the top price, cost 3,000,000,000. Use a 64-bit integer in C++ and Java.
