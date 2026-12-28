## Pattern

A cheapest route with one special move to spend. Make "is it spent?" part of each place in the search, then run Dijkstra's algorithm on the pairs.

## Key insight

Two walks at the same node are not equal if only one still has its coupon. So each node keeps two costs, and spending the coupon is a one-way arrow from the first copy of the graph to the second, at half price.

## Questions that lead there

1. Show `question`. What does the cheapest route cost with no coupon? Which edge would you halve?
2. How would you be sure which edge is best, with no cleverness at all? Show `every-edge`, then step through it.
3. How many searches is that for 200,000 edges?
4. Could you find the cheapest plain route first, and halve an edge on it? Show `plain-route`, then step through it. What did it never try?
5. Two walks both stand on node 3. One has paid 2 and spent its coupon, the other has paid 5 and kept it. Which one would you throw away?
6. So what must the search know about each walk, besides its node?
7. Show `two-copies`, one stage at a time. Why does no arrow lead back up?
8. Every arrow now has a plain cost of 0 or more. Which algorithm finds the cheapest route?
9. Show `walk`, then step through it. Why is node 3 taken twice, and which of the two leads to the answer?
10. An 11 for node 4 is crossed out near the end. Where did it come from, and why is it safe to skip?

## Traps

- **Halving an edge of the cheapest plain route.** Ask: "Could the coupon make a costlier route the best one?" Let them run `wrong-path-trap`.
- **Keeping one cost for each node.** The cheaper walk to node 3 has no coupon left. Let them run `example-1`: it gives 11, not 9.
- **Spending the coupon twice.** A half-price arrow must land in the used copy, and only start from the other one. Let them run `two-hops-only`: halving both edges gives 10, not 15.
- **Returning only the cost with the coupon left.** That walk never spent it. Let them run `example-3`: it gives 7, not 3.
- **Rounding the half up.** Half of 7 is 3 here. Let them run `example-3`.
- **Stopping when node n is first written.** A lower cost may still come. On `example-1` that gives 11. Stop only when node n is taken from the heap.

## Prerequisites

- Dijkstra's algorithm with a min-heap, skipping entries that are out of date.
- A graph stored as a list of outgoing edges for each node.
