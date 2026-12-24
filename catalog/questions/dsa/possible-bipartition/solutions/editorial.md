## Try every split

Each dislike sets one rule: the two people go in different groups. The hard part is that nobody says which group they belong in. A choice for one person can cause trouble several dislikes away.

The simplest way is to guess. Each person goes in group 0 or group 1, so `n` people have 2ⁿ splits. Take a split and check every dislike. If each one joins the two groups, the answer is `true`. If one has both people in the same group, try the next split.

The picture below runs `greedy-trap`, a line of four people. Watch for the red line: one is enough to rule a split out.

<figure data-figure="every-split"></figure>

It is correct, because no split is skipped. But every extra person doubles the number of splits, and 2,000 people have about 10⁶⁰². Each split costs a pass over the `n` people and up to `m` dislikes, so this is O(2ⁿ × (n + m)) time. The split being tried takes O(n) space.

## Colour people with a walk over the dislikes

We want to place each person once and never go back. The order matters. The picture below places the same four people in number order, and gets stuck.

<figure data-figure="label-order"></figure>

Person 3 was placed before anyone they dislike. That was a guess, and person 4 paid for it.

So don't take people by number. Follow the dislikes. Put one person in group 0. Everyone they dislike must be in group 1, and everyone those people dislike must be back in group 0. After the first person, nothing in their set is a guess.

Think of the group as a colour, 0 or 1. Keep a queue: the coloured people whose dislikes are still to be checked. Take a `person` from the front and look at each `other` they dislike:

- `other` has no colour: give them the opposite colour, and add them to the queue.
- `other` has the opposite colour: this dislike is fine.
- `other` has the same colour: no split works, so return `false`.

People are the nodes of a graph, and dislikes are its edges. A queue visits the nearest nodes first, so this is breadth-first search. A graph that two colours can split this way is called bipartite.

One walk reaches only the people linked to its start. When the queue runs empty, start again from anyone who has no colour. Their group is a free choice, because no dislike joins two sets.

The picture below runs the fourth example. Watch person 4, who is reached through person 2 and again through person 3. Both paths must agree.

<figure data-figure="walk"></figure>

### When two paths disagree

The picture below runs `five-ring-trap`. The groups spread both ways round the ring, and meet between persons 3 and 4.

<figure data-figure="clash"></figure>

The group changes at every dislike. Going round a ring of odd length therefore brings you back needing the other group. A triangle is only the smallest such ring, so looking for triangles alone answers `true` here, which is wrong.

### Why it's correct

If the walk ends without a clash, every dislike was checked and joins two colours. The colours are then a split that works.

If it finds a clash, no split works. Every colour in the set was forced by its first person. Starting with the other colour swaps them all, and the two clashing people still match.

Walking from person 1 only breaks this. On `triangle-with-spare`, person 1 dislikes nobody, so that walk never sees the triangle and returns `true`.

### Cost

Each person joins the queue once, and each dislike is checked at most once from each end. That is O(n + m) time. The lists of who dislikes whom take O(n + m) space, and the colours and the queue take O(n) more.
