## Build every ordering, then remove repeats

The numbers in a combination have no order. But a search that adds one candidate at a time builds them in some order. So the same combination can come out more than once.

The simplest search keeps the amount still left. At each step it tries every candidate that fits, takes it away, and goes on with what is left. Nothing left means the picks add up to the target. An amount smaller than every candidate is a dead end. To drop repeats, sort each finished list and keep it in a set.

The picture below runs this on candidates 2 and 3 with target 7. Each node is the amount still left, and each line is the candidate taken away. Watch the green nodes. Three of them reach 0, but the set ends with one combination: 2, 3, 2 and 3, 2, 2 are 2, 2, 3 again.

<figure data-figure="every-order"></figure>

It is correct. Every order of every combination is built, so none is missed, and the set drops the repeats. But the work grows with the number of orders. With `c` candidates, target `t` and smallest candidate `m`, a path is at most `t/m` picks long, and each node can branch `c` ways. That is up to about `c^(t/m)` calls, and a combination of `k` different numbers is built once for each of its orders.

## Backtrack from a start index

Build each combination in one order only, smallest first. Then no repeat is ever made, and no set is needed.

Sort the candidates first. Each call remembers `start`, the position of the last candidate taken, and tries only candidates from there on. Passing the same `start` down lets a candidate be taken again. Never going back to a smaller one means a 3 is never followed by a 2. The order 2, 3 covers that combination already.

Sorting gives a second saving. Once a candidate is bigger than the amount left, every later one is too, so the loop stops there.

The picture below runs it on the same example. The greyed candidate comes before `start` and may not be taken. Compare the tree with the one above. After a 3, no 2 is tried, so both repeat branches are gone. The 2 under the 5 is now a dead end, and 2, 2, 3 is built once.

<figure data-figure="start-index"></figure>

This is backtracking: take a candidate, go deeper, then take it back and try the next one. The take-back matters. The current list is shared by every call, so each call removes its pick before the loop moves on.

### Why nothing is missed or repeated

Write any combination with its numbers sorted. That sorted list is one path of the search: each number is the last one or bigger, and every amount on the way is positive. The search walks every such path, so it finds every combination. It walks no other order, so it finds each one once.

Two near-misses break this. Passing `i + 1` instead of `i` forbids taking a candidate twice, so candidate 2 with target 4 gives nothing instead of 2, 2. Starting every call from the first candidate brings the repeats back: with 2, 3 and 5 and target 10, the combination 2, 3, 5 comes out six times.

### Cost

The tree can still have about `c^(t/m)` calls in the worst case, because the answers themselves can be that many. Each combination found costs up to `t/m` to copy. The call stack and the current list are at most `t/m` deep, so the extra space is O(t/m), not counting the answer.
