## Merge from the smaller end inward

Only the two ends can be checked for a match right away, so start there: the first element and the last. Call them the left end and the right end.

If they are equal, they can stay as they are. Drop both and move inward. Nothing is merged, so nothing is counted.

If they differ, the smaller one has to change. The only way to change it is to merge it with its neighbour on the inside. That merge is forced, so it is always safe. Do it, count one operation, and move that pointer inward. The neighbour now holds the sum, and the walk continues from there.

Stop when the two ends meet. Each step either removes a matching pair or costs one merge, so the walk takes at most n steps: O(n) time. The working copy of the array takes O(n) space.

Walkthrough on `[4, 1, 2]`:

| Left end | Right end | Action | Merges so far |
|---|---|---|---|
| 4 | 2 | 2 is smaller, so merge it into the 1: the array becomes [4, 3] | 1 |
| 4 | 3 | 3 is smaller, so merge it into the 4: the array becomes [7] | 2 |

The answer is 2. The ends 4 and 2 can never match without a merge, and one merge leaves [5, 2] or [4, 3], which are not palindromes. So two is the least.
