## Try every root

Any key can be the root. Once a root is picked, the keys on its left and on its right form two smaller trees, and every key in them sits one level deeper than it would in its own tree. So the cost of a run of keys is the sum of its search counts, plus the cheapest left part and right part over all roots.

Trying every root and recursing with that rule is correct. But the same runs come up again and again, and the number of calls roughly triples with every extra key. For 200 keys that is hopeless, so this approach is exponential.

## Best cost for every run of keys

Store the answer for every run of consecutive keys, shortest runs first. A run with one key costs its search count. A longer run tries each key as its root, takes the cheapest pair of left and right costs, and adds the sum of the whole run once for the level shift. There are O(n^2) runs and each tries O(n) roots, so the time is O(n^3) and the space is O(n^2).

Walk through the first example, keys 2, 4, 7 with search counts 4, 9, 2:

- Single keys: 4, 9, 2.
- The first two keys, 2 and 4, sum to 13. Root 2 gives 13 + 9 = 22. Root 4 gives 13 + 4 = 17. Best is 17.
- The last two keys, 4 and 7, sum to 11. Root 4 gives 11 + 2 = 13. Root 7 gives 11 + 9 = 20. Best is 13.
- All three keys sum to 15. Root 2 gives 15 + 13 = 28. Root 4 gives 15 + 4 + 2 = 21. Root 7 gives 15 + 17 = 32. Best is 21.

The answer is 21, the cost of the tree with key 4 at the root.
