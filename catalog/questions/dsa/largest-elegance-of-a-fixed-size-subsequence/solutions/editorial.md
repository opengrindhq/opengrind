## Try every group of k items

Profit and categories pull against each other. The most profitable items may all share one category, and a new category may cost a lot of profit.

The simplest way is to try every group of `k` items. Work out each group's elegance and keep the best. In the picture below, each group lands in the row for its number of categories.

<figure data-figure="every-group"></figure>

This is correct, but the number of groups explodes. With 30 items and `k` at 12, there are over 86 million. With 100,000 items there is no hope.

Now read the grid by rows. For 2 categories, only the best group matters: 26. For 3 categories, it is 28. All the other groups in a row are wasted work.

## Take the top k, then swap repeats for new categories

So we want just one group for each number of categories: the one with the most profit.

Start with the `k` most profitable items. No group has more profit, so only a group with more categories could beat it.

To gain a category, one item must go. Call an item a repeat when a larger or equal item already covers its category. A repeat can go without losing a category. The smallest one costs the least. In its place, take the largest item left whose category is new.

Sort the items by profit, largest first, and both choices are easy. Repeats arrive from largest to smallest, so a stack keeps the smallest on top. New categories turn up further down the list, best first. In the picture below, watch the orange 6 make way for the 3.

<figure data-figure="swap-repeat"></figure>

Pass over any later item whose category is already covered. Swapping it in would lose profit and gain nothing. Stop when no repeat is left: every item then has its own category.

### Why it works

Take any group with, say, 4 categories. Split it into the largest item it has of each category, and the rest.

The group we hold at 4 categories has the same split. Its first part is the best item of each of the 4 best categories, so no other first part is larger. Its second part is the largest repeats in the whole list, so no other second part is larger either.

So each group we hold is the best for its number of categories. The best of those is the answer. This is a greedy method, and comparing the two splits is an exchange argument.

### Keep the best one seen

A swap always adds a category, but it can lose more than it gains. The picture below walks a list where that happens twice.

<figure data-figure="keep-best"></figure>

Here the group before any swap wins with 28. Making every swap and looking only at the end returns 22. So work out the elegance after each swap, and keep the largest.

Giving up the largest repeat is the other near miss. Take `[[10, 1], [9, 1], [5, 1], [4, 2]]` with `k` at 3. Giving up the 5 reaches 27. Giving up the 9 never gets past 25.

### Cost

Sorting takes O(n log n) time. After that, one pass down the list does a constant amount of work for each item. The sorted list, the covered categories and the stack take O(n) space.

Totals can reach 10^14, so C++ and Java need a 64-bit number.
