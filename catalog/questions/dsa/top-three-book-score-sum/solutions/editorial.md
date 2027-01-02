## Sort and add the top three

The three best books can sit anywhere in the list, and nothing marks them.

The simplest way is to add up every choice of three books and keep the highest total. It is correct, because no choice is skipped. But it is O(n³) time. With 100,000 books there are more than 166 trillion choices, far too many to try.

### Why most choices don't matter

Swapping one book for another with a higher score always raises the total, because the other two scores stay the same.

The picture below starts from any three books of the first example and makes one swap at a time. Watch the total rise.

<figure data-figure="swap-up"></figure>

The swaps stop when no book outside the three has a higher score than one inside. Then we hold the three highest scores. So no other choice has a higher total, and we only need to find those three scores.

### Finding the three highest scores

Sorting puts them side by side. Sort a copy of the scores from highest to lowest, then add the first three.

The picture below does this on the same five books. Watch the two scores at the right end: they are never added.

<figure data-figure="sort-and-add"></figure>

The names play no part. They only tell us that each entry is a different book. In the Java code, the library sorts from lowest to highest, so the loop adds from the other end.

### Why it is correct

After sorting, every score past the third is no higher than the three we took. Swapping one of them in can lower the total or leave it the same, but never raise it.

This holds for negative scores too. We must take exactly three books, so the best three may all be negative. On the second example, -2, -5 and -9 are the only scores, and the answer is -16.

### The near-misses

- **Dropping repeated scores.** Two books with the same score are still two books. The picture below keeps each score only once, and the total comes out too low.

<figure data-figure="repeats-dropped"></figure>

- **Trusting the list order.** On the first example, the first three scores are 40, 95 and 12. They add up to 147, not 232.
- **Skipping negative scores.** On the second example that leaves no books, and the code returns 0. The answer is -16.
- **Keeping the total in a 32-bit integer.** Three scores of 1,000,000,000 add up to 3,000,000,000, which does not fit. C++ and Java need a `long long` or a `long`.

### Cost

Sorting n scores takes O(n log n) time. For 100,000 books that is about 1.7 million comparisons. Adding three scores is constant work. The sorted copy takes O(n) space.

Sorting does more than we need, since only three places matter. One pass that keeps the three highest scores so far takes O(n) time and O(1) space. It needs more care: when a new highest score arrives, the old ones must move down a place. Sorting is shorter, and fast enough here.
