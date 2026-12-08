## Pick the tallest each round

Keep a list of the people still to place. Each round, find the tallest one left, add their name to the answer, and remove them from the list. Finding the tallest takes a scan of everyone left, and there are as many rounds as people, so this is O(n²) time and O(n) space.

It is correct. It just does far more comparisons than the list needs.

## Pair each name with its height and sort

Make a pair of `(height, name)` for each person. Sort the pairs by height, largest first. Then read the names out in that order.

The sort moves each name together with its own height, so the names never get separated from the people they belong to. Sorting costs O(n log n) time, and the pairs take O(n) space.

Walk through `names = ["Ruth", "Omar", "Lena"]` and `heights = [140, 190, 160]`. The pairs are (140, Ruth), (190, Omar) and (160, Lena). Sorted from tallest to shortest they are (190, Omar), (160, Lena), (140, Ruth). The answer is `["Omar", "Lena", "Ruth"]`.

Because every height is different, the order of the pairs is never a tie, so the answer is fixed.
