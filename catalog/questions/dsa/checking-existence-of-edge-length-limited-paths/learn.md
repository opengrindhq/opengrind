## Pattern

Answer the queries offline: sort them by limit, add edges in order of distance, and track the groups with union-find.

## Key insight

An edge below one limit is below every larger limit. So with the limits in increasing order, edges are only ever added, and one pass over the sorted edges serves every query.

## Questions that lead there

1. Show `question`. For the first query, which edges may you use? Does the total length of the route matter?
2. In the second query the limit is 6. May you use the edge of distance 6?
3. How would you answer one query, with no cleverness at all? Show `each-query`, then step through it.
4. What does the last query repeat from the first one? What does that cost for 100,000 queries?
5. Must you answer the queries in the order they are given?
6. If one limit is larger than another, what can you say about the edges each one allows?
7. So which query would you answer first, and how would you arrange the edges? Show `sorted-limits`, then step through it.
8. How many times is each edge added in total?
9. Edges are only added now. To answer a query, do you need the route, or only which group each node is in?
10. How could each group have one name that is quick to find? Show `groups`, then step through it.
11. What happens when both ends of a new edge already lead to the same root?
12. The answers come out in limit order. How do they get back to the order given?

## Traps

- **Letting in an edge equal to the limit.** Ask: "Is 9 strictly less than 9?" Let them run `edge-equals-limit`.
- **Adding up the distances along the route.** Ask: "Does the limit apply to the whole route, or to each edge?" Let them run `example-1`.
- **Using an edge in one direction only.** Ask: "The edge is written from 1 to 0. Can you go from 0 to 1?" Let them run `duplicate-edges`.
- **Returning the answers in limit order.** Ask: "Which query does your first answer belong to?" Let them run `example-1`.
- **Pointing a node at a node, not a root at a root.** Ask: "What happens to the rest of the group that node was in?" Let them run `star-graph`.
- **Comparing parents, not roots.** Ask: "Can two nodes be in one group and have different parents?" Let them run `deep-chain`.

## Prerequisites

- Sorting a list by one of its values.
- Searching a graph from one node.
- Union-find helps, but the lesson builds it from parents and roots.
