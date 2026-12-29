## Sort by the last item's cycle

The rule is about whole cycles, but a permutation is made one item at a time. While you place items, you can't easily tell how long each cycle will turn out.

The direct way is to list every permutation and follow its arrows. For 6 items that is 720 permutations, and 276 of them count. For 15 items it is already more than a trillion. We need to count without listing.

So don't place items one by one. Place one whole cycle. The last item is always in exactly one cycle, so sort the permutations by that cycle. The picture below shows every cycle that item 6 can be in. Watch how many there are of each length, and how many items each one leaves.

<figure data-figure="last-cycle"></figure>

Take that cycle away, and the items left over must form short cycles among themselves. That is the same question with fewer items. For `n` items this gives three cases:

- Item `n` stays in place: `1` way, and `n - 1` items are left.
- It is in a cycle of two: `n - 1` ways, and `n - 2` items are left.
- It is in a cycle of three: `(n - 1) × (n - 2)` ways, and `n - 3` items are left.

Multiply each number of ways by the count for the items left, then add the three.

Every count needs only smaller ones, so work up from the smallest. With no items there is one way: do nothing. The picture below does this up to 6 items. Watch the three coloured boxes behind the green one. Each belongs to one case.

<figure data-figure="build-up"></figure>

Keeping each smaller answer and building the next one from it is called dynamic programming.

### Why nothing is missed

The last item is in one cycle of length 1, 2 or 3, so every permutation that counts is in exactly one case. Within a case, the cycle and the arrangement of the other items together fix the whole permutation. Two different choices never give the same one.

### The choice that is easy to forget

In a cycle of three, item `n` moves to one of `n - 1` items. That item then moves to one of `n - 2` others. Going round the other way is a different cycle, so both orders count.

The picture below runs a version that counts only the first choice. It is right up to 3 items, then returns 15 for `n = 4`, where the answer is 18.

<figure data-figure="one-choice-short"></figure>

### Keep the numbers small

The count passes 1,000,000,007 at 15 items, so take the remainder at every step. In C++ and Java, one product needs more care. Near `n = 100,000`, `(n - 1) × (n - 2)` is about 10 billion. Times a count of up to a billion, that no longer fits in 64 bits. Take the remainder of `(n - 1) × (n - 2)` first, then multiply.

### Cost

Each count takes a few multiplications and additions, so `n` counts take O(n) time. The list of counts takes O(n) space. Only the last three are ever read, so three variables would do, for O(1) space.
