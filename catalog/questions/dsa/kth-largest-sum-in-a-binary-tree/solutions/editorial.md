## Count the totals above each one

Total every level first. That gives a list of `L` numbers, one per level. The question is then only about ranking.

For each total `t`, count how many totals are bigger than it, and how many are at least as big. If fewer than `k` totals are bigger and at least `k` are at least as big, then `t` sits in place `k`. This is correct, and it handles repeated totals, because equal totals are counted together. But every total needs two full passes over the list, so the work is O(L²). A tree with 60,000 single-node levels makes that about seven billion steps.

## Sort the totals

Sort the `L` totals from largest to smallest and read position `k`. Sorting costs O(L log L), so the whole method is O(n + L log L) with the walk. It is fast enough at these limits. It is also the easiest version to check by eye.

## Keep the k largest in a min-heap

Only the `k` largest totals can ever be the answer. A total smaller than all of those can never climb into place `k`, so it can be dropped at once.

Hold the `k` largest totals so far in a min-heap. Its top is the smallest of them, which is the candidate answer. For each new total: if the heap holds fewer than `k` totals, push it. Otherwise, if the new total beats the top, replace the top with it. When the walk is done, the top is the answer, or `-1` if there were fewer than `k` levels.

On the first example, the tree `[4, 7, 2, 9, null, 1, 3]` with `k = 2`. The totals are 4, 9 and 13. The heap takes 4, then 9, so it holds `[4, 9]`. The total 13 beats the top 4, so 4 leaves and 13 enters, leaving `[9, 13]`. The top is 9, the answer.

The walk is O(n), and each total costs O(log k) on the heap, so the whole method is O(n + L log k) time and O(n) space for the walk.
