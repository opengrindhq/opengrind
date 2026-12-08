## Scan for each team

For each team, check whether any edge names it as the weaker side. Keep the teams that pass. If exactly one team passes, return it; otherwise return -1. This is O(n * m) time and O(1) extra space. With at most 100 teams and at most 4,950 edges, that is about half a million checks, so it is fast enough at these limits. Say so in an interview, then show the faster version.

## Mark the weaker side

A team has a stronger team exactly when some edge names it as the weaker side. So mark every weaker side in one pass over the edges. The teams never marked are unbeaten. If there is exactly one, it is the champion. If there are two or more, there is no unique champion and the answer is -1. This is O(n + m) time and O(n) space.

Walkthrough on the third example, `n = 3` and `edges = [[0, 2], [1, 2]]`. Marking the weaker sides marks only team 2. Teams 0 and 1 stay unmarked, so there are two unbeaten teams and the answer is -1.
