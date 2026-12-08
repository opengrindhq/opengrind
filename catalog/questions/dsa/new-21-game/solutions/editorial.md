## Add up the window again for every total

Let `chance[t]` be the probability that the player's total ever reaches `t` while she is still drawing, or ends on `t`. The chance of total `t` is the average of the chances of the totals just below it, one for each possible draw. Only totals below `k` lead to more draws, so only those are summed.

The direct version adds up the last `max_pts` chances for each total. That is correct, but it repeats the same additions over and over. The work is O(n × max_pts) time and O(n) space.

## Keep a sliding window of the chances

Each total's window is the window of the total before it, shifted by one. So keep one running sum. For each total `t`:

1. The chance of `t` is the running sum divided by `max_pts`.
2. If `t` is below `k`, add its chance to the running sum. Otherwise add its chance to the answer.
3. Drop the chance of the total `max_pts` steps back, since it has left the window.

Totals `k` and up are never added to the window. If `n` is at least `k + max_pts - 1`, every finish is at most `n`, so the answer is 1 straight away.

Take `k = 2`, `max_pts = 3`, `n = 3`. The chances are: total 0 has 1, total 1 has 1/3, and the window after total 1 is 4/3.

| Total t | Chance of t | Window after the step | Answer so far |
|---|---|---|---|
| 1 (below k) | 1/3 | 4/3 | 0 |
| 2 (reaches k) | 4/9 | 4/3 | 4/9 |
| 3 (reaches k) | 4/9 | 1/3 | 8/9 |

The answer is 8/9. Each total costs constant work, so the whole run is O(n) time and O(n) space.
