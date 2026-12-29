## Search the merged list for each item

Adding two weights is easy. The hard part is knowing whether an item's value has come before, and where it went.

The simplest way is to look. Start with an empty merged list and take the items of both lists one at a time. Read the merged list from the start. If an entry has the same value, add the weight to it. If none has, put the item at the end. When all items are in, sort by value.

The picture below runs this on the fourth example, `items1 = [[15, 8], [4, 2], [30, 9]]` and `items2 = [[30, 1], [7, 3], [4, 6]]`. Watch the grid, which has a column for each item. Each cross is an entry that was read and had another value.

<figure data-figure="search"></figure>

It is correct, because an item joins the end only after every entry has been read. But a new value always costs a full read, and the list keeps growing. For `n` items in both lists together, that is O(n²) time. The merged list takes O(n) space.

Two lists of 1,000 items can hold up to 1,000 different values, so this still finishes. With 100,000 different values in each list it would not. We need to reach the right entry without reading the others.

## Add weights by value, then sort

The value itself says where a weight belongs. So keep one running total for each value, stored under that value.

A hash map does this. It stores entries under a key, here the value, and finds a key without reading the others. For each item:

1. Look up the total for its value. If there is none, use 0.
2. Add the item's weight and store the new total.

The picture below runs this on the same lists. Watch the values 30 and 4 when they come a second time. Their earlier totals are found at once, and the new weight is added.

<figure data-figure="add-up"></figure>

The totals are right, but they are in the order the values first came. The answer needs them from smallest value to largest. So sort the values, then look up each one's total.

<figure data-figure="in-order"></figure>

The C++ and Java code use a map that keeps its keys in order. They need no separate sort, because walking the map already goes from smallest to largest.

### Why it's correct

Every weight is added exactly once, to the total of its own value. So a value in both lists ends with both weights, and a value in one list keeps the weight it had. Each value has one total, so it appears once in the answer.

The trap is storing the new weight instead of adding it. The picture below runs that mistake on `items1 = [[4, 10], [5, 2]]` and `items2 = [[4, 3], [6, 6]]`.

<figure data-figure="replaced"></figure>

It returns 3 for value 4, and the right total is 13. Lists with no shared value hide this mistake, so always test one that is shared.

### Cost

Adding all the weights takes one lookup and one write for each item. That part is O(n) time on average. Sorting the values takes O(n log n), so the whole answer does too. The ordered map costs the same: each of its lookups takes O(log n).

The totals hold at most one entry for each item, so the space is O(n).
