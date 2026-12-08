## Try every set of deletions

Any answer comes from some set of at most k deleted positions. Try every such set, encode the string that remains, and keep the shortest encoding. The sets are too many for a hundred letters, so this only works on short strings. O(2^n) time in the worst case, O(n) space.

## Best answer for each position and deletions left

Let `best(i, left)` be the shortest encoding of the string from position `i` on, when at most `left` more letters may be deleted. There are two choices at position `i`.

- Delete the letter at `i`. That uses one deletion and moves on to `best(i + 1, left - 1)`.
- Keep it, so a run starts here. The run takes every later copy of the same letter, and deletes each different letter it passes over. Try every place `j` where the run can end. The run's count is the number of copies it took, and the rest of the string is `best(j + 1, left - deletions so far)`.

Walk through `abbcccdd` with `k = 1`. Keeping the first `a` starts a run of one letter, which costs 1. The rest of the string then has one deletion left, and deleting one `b` there gives `bcccdd`, which costs 5. The total is 6. Deleting the `a` instead uses the one deletion and leaves `bbcccdd`, which encodes as `b2c3d2`, also length 6. So the best answer is 6, and two different choices reach it.

The table has n × (k + 1) cells. Each cell looks at up to n places where its run can end, so the work is O(n² · k) time and O(n · k) space.
