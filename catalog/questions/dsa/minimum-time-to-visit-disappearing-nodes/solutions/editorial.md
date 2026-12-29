## Earliest arrival first

A late arrival does two kinds of harm. It closes one junction, and it also closes every route that needed to pass through it.

### Start with plain shortest times

Suppose nothing vanished. Then we would want the shortest time to each junction, which is Dijkstra's algorithm. It keeps a heap of arrival times, always takes out the smallest, and tries that junction's roads. A heap is a structure that hands back its smallest item quickly.

It is tempting to run that first and look at the vanish times afterwards. Any junction whose shortest time is too late becomes -1. The picture below runs this idea on the test `trap-detour`. Watch junction 1, which vanishes at 1.

<figure data-figure="check-at-end"></figure>

The final check fixed junction 1. But the 3 at junction 2 had already been built on it, and nothing about a 3 looks wrong. So the check has to happen earlier, on every arrival, before anything is built on it.

### Check each arrival when it is made

When a road reaches junction `v` at time `t`, ask two things:

- Is `t` strictly before `v` vanishes?
- Is `t` earlier than the best arrival at `v` so far?

If both hold, write `t` down and put it in the heap. Otherwise drop it. A refused arrival never enters the heap, so no route can go on from it.

The picture below runs this on the fourth example. Watch junction 2: it is refused at 7, then accepted at 5. A refusal rules out one arrival, not the junction.

<figure data-figure="check-on-arrival"></figure>

Junction 3 is never reached in time. The route 0, 1, 3, 4 would take only 7, but it needs junction 3 at time 6, and that one vanished at 5. So junction 4 gets 10, by junctions 1 and 2.

### Why it is correct

Arriving earlier never hurts. Whatever you could do from a junction at time 8, you could do sooner from the same junction at time 5. Every later arrival moves earlier by 3, so each one that was in time still is. That is why one time per junction is enough.

The smallest time in the heap is final. Any other way to that junction goes through an entry still waiting, at the same time or later. Every road takes at least 1, so that way can't arrive earlier.

The word "strictly" matters. Arriving exactly when a junction vanishes is too late, so the test is `t < disappear[v]`. Using `<=` fails the test `exact-arrival-blocked`.

One junction can have several entries in the heap, because a better arrival leaves the old entry behind. When an old one comes out, its time no longer matches the best arrival, so we skip it.

### Cost

Let `m` be the number of roads. Each junction's roads are tried once, when its final time comes out. That is `2m` tries, and each adds at most one entry to the heap. Adding or removing an entry costs O(log m). Building the lists of roads takes O(n + m), so the total is O(n + m log m) time.

The lists of roads, the arrivals and the heap take O(n + m) space.
