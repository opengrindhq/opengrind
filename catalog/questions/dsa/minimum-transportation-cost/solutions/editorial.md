## Try every pairing

Every item needs a partner from the other category. One pair's choice changes what is left for the rest, so the pairs can't be picked one by one without a reason.

First, count. Each pair uses one item from each category, so the two categories must be the same size. If they aren't, return -1. The second example has two items of category 0 and only one of category 1, so its answer is -1.

Now the simplest correct way: try every pairing. Keep the category 0 items in place, put the category 1 items beside them in every possible order, and keep the smallest total. The picture below does this for the last example. Watch the last column, where the 9 is.

<figure data-figure="every"></figure>

It is correct, because no pairing is skipped. But `n` pairs can be made in `n!` ways: 6 for 3 pairs, and over 3 million for 10. Adding up one pairing takes `n` steps, so this is O(n! × n) time, with O(n) space for the lists. There can be 50,000 pairs, so we need a reason to skip almost all of it.

## Pair the heaviest with the heaviest

The 9 was paid for in all six pairings. It had to be. It is the heaviest item, so its pair costs 9 with any partner.

Its partner, though, costs nothing. A pair pays only for its heavier item, and the lighter one is free. So the heaviest item gives us one free partner, and we choose which. The picture below takes two pairs from the first pairing and makes a better choice.

<figure data-figure="heaviest"></figure>

So **give the heaviest item the heaviest partner on the other side**.

Those two are now done. The items left are the same problem, only smaller, so do the same again. If we sort each category, the two heaviest items left are always at the ends of the two lists. The picture below walks the last example this way, from the right.

<figure data-figure="walk"></figure>

It reaches the same 18 that trying all six pairings found.

### Why it's correct

Take any pairing with the smallest total. Say its heaviest item is H, and the heaviest item on the other side is B. If they aren't together, let H's partner and B change places.

H's pair still costs H. The pair that had B now has an item no heavier than B, so it costs the same or less. The total didn't go up, and now H and B are together. Do the same for the items left, and we end with exactly the pairs our method makes. Changing a best answer into ours without losing anything is called an **exchange argument**.

Equal weights are no problem. If two items tie for heaviest, either one can be H.

### The traps

**Pairing in input order.** The order of the input says nothing about weight. The picture below tries it on weights 8, 1, 3, 9 with categories 0, 0, 1, 1.

<figure data-figure="as-given"></figure>

**Heaviest with lightest.** Balancing the pairs sounds fair, but it frees the lightest items and pays for the heavy ones. On the first example it pairs 4 with 1 and 3 with 7. That costs 11, and the answer is 10.

**A 32-bit total.** Each weight fits in 32 bits, but 50,000 pairs at 10^9 each add up to 5 × 10^13. Keep the total in a 64-bit integer.

### Cost

Splitting the items and adding up the costs take O(n) time. Sorting takes O(n log n), so the whole method is O(n log n) time. The two lists hold every item once, which is O(n) space.
