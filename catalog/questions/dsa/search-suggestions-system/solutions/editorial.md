## Filter and sort for every letter

For each prefix of the search word, check every product, keep the ones that start with that prefix, sort them, and show the first three. A letter costs a full pass and a sort, so with m letters and n products the work is O(m · n log n). At these limits that is small enough to pass, but it does the same scan again for every letter.

## Sort once, binary search each prefix

Sort the products once. Products that share a prefix sit side by side in that sorted list, and the first of them is the first product that is not smaller than the prefix. A binary search finds that spot in O(log n). From there, read at most three products and stop at the first one that no longer starts with the prefix.

On the first example, the products sorted are apple, peach, pear, plum, pluot. With the search word pea:

| Typed | First match (binary search) | Shown |
|---|---|---|
| p | peach | peach, pear, plum |
| pe | peach | peach, pear |
| pea | peach | peach, pear |

Sorting costs O(n log n). Each letter then costs O(log n) for the search plus the comparisons while reading, so the whole answer takes O(n log n + m (log n + L)), where L is the length of the longest name compared. The extra space is the sorted copy, O(n).
