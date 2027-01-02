## Collect the linked movies, then put them in order

The links may hold hundreds of thousands of movie ids, in no useful order. Only a few of those movies may be joined to the target, and we need the best of them.

The simplest way is to sort all the movies and go through them from the best down. For each one, search the whole list of links for a link that joins it to the target. Stop once `k` movies are found.

That is correct, but slow. With `n` movies and `m` links, it can read `n × m` links. At the limits that is 100,000 × 200,000, or 20 billion.

The waste is that the same list is read again for every movie. Yet one look at a link tells us everything it can say. Either the target is at one of its ends, and the other end is a linked movie, or the link doesn't matter.

**So read each link once, collect the linked movies, and order only those.**

The picture below collects them for the first example. Watch the last link, which doesn't touch the target.

<figure data-figure="collect"></figure>

A link works both ways, so the target may be the first id or the second. The code checks both ids. No pair is listed twice, so no movie is collected twice.

Now sort the collected movies. The higher rating goes first, and the smaller id goes first in a tie. Then keep the first `k`. The picture below does this, and a tie decides who gets the last place.

<figure data-figure="rank"></figure>

### Why it's correct

Every linked movie shares a link with the target, and we read every link, so none is missed. A movie is collected only from such a link, so a movie two links away never gets in.

After the sort, each movie past the first `k` has at least `k` better ones ahead of it. It can't be in the answer.

If fewer than `k` movies are linked, keep them all. On `no-links` the list is empty, and so is the answer.

### The trap

It is easy to sort by rating and forget the ids. The picture below does that on `tie-by-edge-order`, where every rating is 5 and `k` is 2.

<figure data-figure="ties"></figure>

With nothing to break the tie, the order of the input decides the answer. Compare the ids whenever two ratings are equal.

### Cost

Reading the links takes O(m) time. Sorting the `d` linked movies takes O(d log d), so the total is O(m + d log d). The lists take O(d) space.

When `k` is much smaller than `d`, a heap that holds only the best `k` movies brings the sorting part down to O(d log k). At these limits the plain sort is fast enough.
