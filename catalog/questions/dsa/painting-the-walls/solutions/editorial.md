## Try every set of paid walls

Pick any non-empty set of walls for the paid painter. Each paid wall covers itself plus the number of units it takes, since the free painter can paint that many walls in the meantime. The set works if the covered count reaches the number of walls. Add up the cost of each working set and keep the cheapest. Every set is checked, so the answer is right, but there are 2^n sets. Time is O(2^n * n), space O(n).

## Cheapest cost for each number of walls covered

Only two things matter about a set of paid walls: its cost, and how many walls it covers. So keep, for each count c from 0 to n, the cheapest set that covers exactly c walls, or at least c with counts above n folded into n.

Start with best[0] = 0 and every other count unreachable. Take the walls one at a time. Wall i can extend any reachable count c to min(n, c + time[i] + 1), paying cost[i] more. Walk the counts from high to low so that a wall is never used twice in one step. After all walls are processed, best[n] is the answer. Time is O(n^2), space O(n).

Walkthrough on example 2, with costs 7, 3, 9, 4, 2 and times 2, 1, 3, 1, 1. After wall 0 (covers 3 for cost 7), best[3] = 7. After wall 1 (covers 2 for cost 3), best[2] = 3 and best[5] = 10. Wall 4 covers 2 for cost 2, so from best[3] = 7 it reaches best[5] at 9. The answer is 9, from paying walls 0 and 4.
