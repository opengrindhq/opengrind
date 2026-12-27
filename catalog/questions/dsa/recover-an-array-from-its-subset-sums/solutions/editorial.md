## Peel off one entry at a time by the smallest gap

We have every sum, but no sum says which entries went into it. Every entry is itself one of the sums, from the subset that takes only that entry. So we could try every choice of `n` sums as the array and check each one. For `n = 15` that means choosing 15 values out of 32,768, which is hopeless. We need to find the entries one at a time.

### The two smallest sums give away an entry

The smallest sum takes every negative entry and nothing else. The next smallest must change that choice as little as possible. It changes only the entry closest to zero: it adds that entry if it is positive, or drops it if it is negative. Either way, the gap between the two smallest sums is the size of that entry.

The picture below shows the subsets of `[3, -5, 6]`, as if we could see the entries. Look at the first two rows. Then look at how the rows split into those without 3 and those with it.

<figure data-figure="with-and-without"></figure>

Only the two smallest sums carry this promise. Further along, 0 and 1 are neighbours too, but no entry is 1.

### Pair the sums and keep one half

So the sums come in pairs, one gap apart. In each pair, one subset leaves the entry out and the other takes it. If we can find the half that leaves it out, we hold the subset sums of a smaller array. Then we repeat.

To pair them, go from the smallest sum up. The smallest sum without a partner can't be the larger one of a pair, because its partner would be smaller and still free. So its partner is exactly one gap higher. Count the copies of each sum, so that each copy is used once.

Now choose a half. The empty subset takes no entry, so its sum, 0, belongs to the half that leaves the entry out.

- If 0 is among the smaller sums, taking the entry raises a sum. The entry is `+gap`, and we keep the smaller half.
- If not, taking it lowers a sum. The entry is `-gap`, and we keep the larger half.

The picture below runs this on the same sums, now shuffled. Watch which color holds 0 at the end of each round.

<figure data-figure="pair-and-keep"></figure>

### When sums repeat

Two equal sums at the front make a gap of 0. That is not a mistake: it means some entry is 0. Every sum then pairs with an equal copy, and half the copies stay.

<figure data-figure="repeats"></figure>

### Why it's correct

Each round keeps exactly the subset sums of the entries not yet found. After `n` rounds only the empty subset's 0 is left.

Sometimes both halves hold 0, as with the sums -3, 0, 0 and 3. Then either sign works. If the entry were `-gap` and 0 were also in the smaller half, some group of entries containing `-gap` would add up to 0. Flip the sign of every entry in that group, and the whole set of sums stays the same. So an array with `+gap` fits too.

The common mistake is to record every gap as a positive entry. On the sums -1, 0, 1 and 2 that returns `[1, 2]`, which can never make -1. The answer is `[-1, 2]`.

### Cost

Sorting `2^n` sums takes O(n · 2^n) time. Each round is one pass over the sums in play, and their number halves every time. All the passes together touch fewer than `2 · 2^n` sums, so sorting dominates. The halves and the counts take O(2^n) space.
