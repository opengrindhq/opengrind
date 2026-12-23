## Try every value as the left end

A range that is narrow for two lists may miss the third. We have to choose a number from every list at once, and with many lists there are far too many combinations.

Choosing the bottom settles the rest. Say the range starts at 4. Then each list should offer its first number at 4 or above, because any later number only pushes the top up. The top is the largest of those picks.

The bottom can always be a number from the lists. If no number sat there, we could raise the bottom and lose nothing.

So try each distinct value as the bottom. The picture below does this on the first example. Each column is a value, so you can see how wide each range is.

<figure data-figure="every-bottom"></figure>

If a list has no number at or above the bottom, no range from there works, and we skip it. We go through the bottoms in increasing order. So a later range of equal width never replaces an earlier one.

Each list is sorted, so a binary search finds its pick. Let `N` be the total count of numbers, `V` the number of distinct values, and `n` the length of the longest list. Sorting the values and searching every list for each takes O(N log N + V · k · log n) time. With 3500 full lists, that is hundreds of millions of searches, which is too slow. The space is O(N).

## Min-heap with one pointer per list

Look at two neighbouring steps above. When the bottom went from 1 to 2, only list 0 changed its pick. The searches in the other lists found what we already had.

So keep the picks, and change only the one that has to change. Start with the first number of every list. The top is then as low as it can be, so only raising the bottom can narrow the range. The bottom is the smallest current number, so its list moves on to its next number.

That needs the smallest of `k` numbers at every step. A min-heap, a structure that hands back its smallest entry quickly, gives it. Each entry holds a number, its list and its position. The top of the range is easier: numbers only go up, so one variable keeps the largest seen.

In the picture below, blue marks the current numbers. Compare the last row with the one above: the same widths appear, with no searching.

<figure data-figure="move-smallest"></figure>

This is a k-way merge: it visits the numbers of many sorted lists in order, by comparing one from each.

### Why nothing is missed

Every number crossed out was the smallest current number, and we measured its range before moving on. The other lists had nothing lower left to offer, so no range with that bottom is narrower.

We stop when the list to move has no next number. Any range with a higher bottom would miss that list.

The bottom can come from any list. On `nums = [[1, 100], [50, 51], [52, 53]]`, trying only the first list's numbers gives `[1, 52]`. The answer is `[51, 100]`.

Ties need care too. On `nums = [[1, 5], [2, 6]]`, both `[1, 2]` and `[5, 6]` have width 1, and the smaller bottom wins. Bottoms never go down, so replace the best only when the new width is strictly smaller.

### Cost

Each number enters the heap at most once, and each change to the heap costs O(log k). That is O(N log k) time. The heap holds one entry for each list, so the space is O(k).
