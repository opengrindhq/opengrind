## Check every node of p's climb against q's climb

We can only go up, one parent at a time. Going up from `p` to the root is easy, and so is going up from `q`. The hard part is telling where the two climbs join.

The answer is the lowest node on both climbs. So try the nodes of `p`'s climb in order, starting with `p` itself. For each one, climb all the way from `q` and look for it. The first one found is the answer.

The picture below runs this on the first example. Watch the row fill with the same climb again and again.

<figure data-figure="every-node"></figure>

Call the tree's height `h`. We may climb from `q` once for each node of `p`'s climb, so this is O(h²) time and O(1) space. A tree can be one long chain, so `h` can be close to 100,000. That is billions of moves, far too slow.

## Remember p's climb

We climb from `q` again only because we forget what we saw. So climb from `p` once and keep every node in a set. Then climb from `q`, and stop at the first node already in the set.

<figure data-figure="remember"></figure>

The first kept node is the lowest one, because `q` meets the nodes above it from the bottom up. Keep `p` too: when `p` sits above `q`, as in the second example, `p` is the answer.

Each climb is made once, so this is O(h) time. The set holds `p`'s whole climb, which is O(h) space.

## Count first, then climb

To drop the set, move both nodes up until they stand on the same one. But which should move? It is tempting to move the larger number, as if parents had smaller numbers.

<figure data-figure="larger-number"></figure>

Numbers say nothing about height. So move both up together instead. The rest of the pictures use a taller tree, the test `depth-gap`.

<figure data-figure="in-step"></figure>

They miss each other because `q` starts deeper, so it has more moves to make. That gap is something we can count. Climb once from each node to find its depth. Move the deeper one up until the depths match, then move both together.

<figure data-figure="count-first"></figure>

From the same depth, both are equally far below the answer, so they reach it on the same move. They can't meet lower, because no lower node is on both climbs.

Each node climbs at most twice: O(h) time, and O(1) space for a few numbers.

## Two climbs each

We can also make the climbs equal without counting. Put pointer `a` on `p` and `b` on `q`, and move both up together. When `a` has gone past the root, it starts again at `q`. When `b` has, it starts again at `p`.

<figure data-figure="two-rounds"></figure>

Say `p` is `x` moves below the answer and `q` is `y` moves below it. From the answer it takes `s` moves to go past the root. Pointer `a` makes `x + s` moves, one to start again, then `y`. Pointer `b` makes `y + s`, one to start again, then `x`. The totals are equal, so they arrive together.

If `x` and `y` are equal, they meet on the first climb. If not, one is always ahead on the first climb, so they can't meet above the answer there. On the second climb, they reach the answer before any node above it.

Here a pointer stands on `-1` for one move. That is not a node, so check for it before reading a parent.

Each pointer makes at most two climbs: O(h) time and O(1) space. That is no cheaper than counting first, only shorter to write. Two pointers moving over one structure like this is called the two pointers technique.
