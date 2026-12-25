## Try every group size

One group size has to work for every number in the deck, and nobody tells us what that size is.

The order of the cards doesn't matter. A group holds only one number, so what matters is how many cards each number has. Count them first.

A number with 9 cards can be cut into groups of 3, with none left over. Groups of 2 leave one card without a group. So a size works only when it divides every count evenly.

The simplest way is to try each size, from 2 up to the number of cards. For each size, divide every count by it. One count with a remainder rules the size out. The first size that leaves no remainder anywhere gives `true`.

The picture below runs this on the last example, which has six 20s and nine 40s. Watch for the red card: it's the one with no group.

<figure data-figure="every-size"></figure>

This is correct, because every possible size is tried. Let `n` be the number of cards and `k` the number of different numbers. There are up to `n - 1` sizes, and each may check `k` counts. That is O(n × k) time and O(k) space for the counts.

When no size works, all of them get tried. Most of that work can be skipped.

## Greatest common divisor of the counts

Instead of trying sizes, find the biggest one that divides every count. If it's at least 2, it is a valid group size. If it's 1, nothing bigger divides them all, so no group size works. One number settles the question.

That number is the greatest common divisor of the counts. To find it for two counts, cut the bigger one by the smaller and keep what is left over.

Take 9 and 6. Cutting 6 off 9 leaves 3. A size that divides 9 and 6 must also divide that 3. And a size that divides 6 and 3 also divides 9, which is 6 + 3. So 6 and 3 share exactly the sizes that 9 and 6 share, and they are smaller. Repeat until nothing is left over. This is Euclid's algorithm.

The picture below runs it on the same example. Watch the red part of `a`, the cards left over: they become the next `b`.

<figure data-figure="cut-down"></figure>

The result for the first two counts is then cut against the third count, and so on. A size that divides all of them divides each result along the way, so none is lost.

### The near misses

It's tempting to check only that the smallest count is at least 2. On `[1, 1, 2, 2, 2]` the counts are 2 and 3. Both are big enough, but they share no size. The picture below shows the last piece shrink to one card.

<figure data-figure="only-ones"></figure>

Using the smallest count as the group size fails too. In the last example the smallest count is 6, and 6 doesn't divide 9. Groups of 3 still work.

### Cost

Counting takes one pass over the deck. After the first count the shared size only shrinks, so all the cutting together is a couple of steps for each count, plus a few more. That is O(n) time. The counts take O(k) space.
