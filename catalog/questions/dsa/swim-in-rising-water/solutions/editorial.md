## Raise the water one level at a time

For each time `t` from 0 upward, walk from the start through the cells at or below height `t`. The first `t` that reaches the finish is the answer. Every level walks the grid again, so with n² cells and up to n² levels it is O(n⁴) time and O(n²) space. At n = 50 that is still small enough to finish, but it does the most repeated work of the three.

## Cheapest route by the highest cell

Each cell has a best time to be reached: the highest cell on the best route to it. Search outward from the start with a priority queue, always taking the cell with the lowest such time next, and push each neighbour with the larger of the current time and its own height. The first time the finish comes off the queue is the answer. This is O(n² log n) time and O(n²) space.

## Open cells in order and join neighbours

Heights are all different and fill the range 0 to n² − 1. So open the cells in order of height. Each one joins the groups of its open neighbours, using union-find so that joining and checking are close to constant time.

The answer is the first height whose opening connects the start and the finish. Before that there is no route, and the cell just opened is on the route that finally exists. This is O(n² α(n²)) time and O(n²) space.

On `[[0, 6, 2], [1, 5, 3], [4, 8, 7]]` the cells open in the order of their heights.

- 0 and 1 open and form the start's group. 2 and 3 form a separate group.
- 4 opens and joins the start's group. 5 opens and joins it too, pulling in the group holding 2 and 3.
- 6 opens and joins the group.
- 7 opens next to the open cell holding 3, which is in the start's group. The start and the finish now share a group, so the answer is 7.
