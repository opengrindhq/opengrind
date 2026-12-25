## Sort the counts, take the biggest first

Removing entries is easy. The hard part is choosing which values should go, because each one takes all its copies with it. Trying every set of values works, but `d` different values make 2^d sets.

So put the copies of each value in a pile. Choosing a value removes one whole pile, and we want at least half the list gone in as few piles as we can.

One rule is to take the values as they come. The picture below tries it on `arr = [7, 6, 9, 6, 9, 5, 9, 5]`. The brace marks half of the list: watch how slowly the first piles fill it.

<figure data-figure="first-seen"></figure>

That rule chose three values, and two are enough. Every pile costs the same, one value, but a big pile removes more entries. So the big piles should go first.

Count the copies of each value and sort the counts, biggest first. Remove piles in that order, and stop once half the entries are gone. Taking the best choice at each step like this is called a greedy algorithm.

<figure data-figure="biggest-first"></figure>

### Why nothing is missed

Take any set of `m` values. Its piles can't hold more entries than the `m` biggest piles do. So if the `m` biggest fall short of half, every set of `m` values falls short too. We stop at the first `m` that reaches half, so no smaller answer exists.

One detail is easy to get wrong: exactly half is enough. On `arr = [1, 1, 2, 2]`, removing the 1s leaves two of the four entries, so the answer is 1. Code that insists on more than half returns 2.

### Cost

Counting takes O(n) time. There can be as many counts as entries, so the sort takes O(n log n) time at worst. The counts take O(n) space.

## Bucket the counts, take the biggest first

The sort is the slow part, and we can do without it. A pile can't be bigger than the list, so its size is a whole number from 1 to `n`. That is few enough to give every size its own bucket.

A bucket needs only a number: how many piles have that size. The picture below fills the buckets from the counts.

<figure data-figure="fill-buckets"></figure>

Now read the buckets from the biggest size down. The piles come out in the same order as after a sort. Placing items by their value and reading them back in order is called a bucket sort. Watch the last step, where only one of the two piles in a bucket is needed.

<figure data-figure="read-buckets"></figure>

### Why it's correct

The piles still leave biggest first, so the reason above holds unchanged. Piles in the same bucket have the same size, so it doesn't matter which one goes first.

Check the target before each pile, not once per bucket. On `arr = [1, 2, 3, 4]`, all four piles share bucket 1. Emptying that bucket in one go would give 4, but two values are enough.

### Cost

Counting takes O(n) time, and so does filling the buckets. The walk passes at most `n` buckets and takes at most one pile per value. That is O(n) time in total. The counts and the `n + 1` buckets take O(n) space.
