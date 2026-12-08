## Try every order of keys

Any route picks up the keys in some order. Between two pickups, the route is a plain walk that may pass only locks whose keys are already held. So for each order of the keys, add up the shortest walks from the start to the first key, from there to the second, and so on. The smallest total over all orders is the answer.

With six keys there are 720 orders, and each one needs six searches over the grid. That is O(k! · k · m · n) time. It is correct, but it repeats the same searches many times over, so it is the slowest approach here.

## Search over cell and keys held

Walking one step at a time, the state is more than the cell you stand on. The keys you hold decide which locks you can cross. So each state is a cell plus a set of keys. Store the set as bits: bit 0 for `a`, bit 1 for `b`, and so on.

Search outwards from the start, one step per level. Stepping onto a key sets its bit. Stepping onto a lock is allowed only if its bit is already set. The first state that holds every key is the answer, since the search reaches states in order of steps. If the search runs out of states first, the answer is -1.

There are at most 30 × 30 cells and at most 2^6 key sets, so the search has at most about 58,000 states. That is O(m · n · 2^k) time and space.

On `["@A.b", "..a.", "...#"]`, the search goes:

| Step | Cell | Keys held | Note |
|---|---|---|---|
| 0 | start (0, 0) | none | |
| 1 | (1, 0) | none | |
| 2 | (1, 1) | none | lock A at (0, 1) is blocked |
| 3 | (1, 2) | a | picks up a |
| 4 | (0, 2) | a | |
| 5 | (0, 3) | a, b | picks up b, so every key is held: answer 5 |

Lock A is never entered, because the route to b does not need it.
