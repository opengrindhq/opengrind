## Two vehicle types, one shared pool

Think of each vehicle type as needing its own connected network. A network that connects `n` cities needs at least `n - 1` roads, so each type needs a spanning tree of `n - 1` roads. The two trees can share roads, but only type 3 roads are usable by both. So the most the two trees can share is `n` minus the number of groups that the type 3 roads leave on their own.

## Share first

Join cities using only type 3 roads, with a disjoint set (union-find). Count the groups left, and call that `g`. These shared roads form a forest, which is the most sharing possible. Next, add type 1 roads to join the groups for two-wheelers, and type 2 roads for four-wheelers. If either vehicle type still has more than one group, return `-1`.

Otherwise the roads you keep are `(n - 1) + (n - 1) - (n - g)`, which is `n - 2 + g`. Every other road can go, so the answer is the number of roads minus `n - 2 + g`.

Walkthrough on example-1 (`n = 4`, five roads): the type 3 roads 1-2 and 2-3 leave two groups, `{1, 2, 3}` and `{4}`, so `g = 2`. Both vehicle types connect everything. Keep `4 - 2 + 2 = 4` roads, and `5 - 4 = 1` road can go.

Complexity: O(M log N) time in the worst case with path halving alone (close to linear in practice, and O(M * alpha(N)) if you also union by size), and O(N) space for three arrays.
