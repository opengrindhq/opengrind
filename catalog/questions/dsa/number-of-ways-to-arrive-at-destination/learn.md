## Pattern

Shortest paths on a weighted graph, where the question asks how many shortest paths there are.

## Key insight

A shortest path is built from shortest paths. Once you know the quickest time to each intersection, the number of quickest routes into an intersection is the sum of the counts from each neighbour that gives the same best time. Settle the intersections in order of time, so each count is final when it is used.

## Questions that lead there

1. How many routes are there from 0 to the last intersection if you list them all? Does that scale?
2. Suppose you know the quickest time to the last intersection. Which neighbour's route could be the last road?
3. How do you know the quickest time to a neighbour is final?
4. When a road reaches an intersection in exactly the best time so far, what should happen to the count?
5. When a road reaches it in less time, what should happen to the count?

## Traps

- **Counting the fewest roads.** Ask: "Does the quickest route always use the fewest roads?" Let them run `fewest-roads-trap`.
- **Replacing the count on a tie.** Ask: "If two routes tie, is there one route or two?" Let them run `diamond`.
- **Leaving out the modulo.** Ask: "What if the count is larger than the answer can hold?" Let them run `layered-diamonds`.

## Prerequisites

- Graphs as adjacency lists.
- A shortest-path search with a priority queue.
- Dynamic programming in one line: a count built from smaller counts.
