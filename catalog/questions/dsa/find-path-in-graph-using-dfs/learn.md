## Pattern

Walk a graph in a fixed order and keep the route you stand on. Add a vertex when you enter it, and drop it when you step back from it.

## Key insight

The vertices you have visited are not the route: some were dead ends. So drop each vertex from the end of the route when you step back from it. What is left is always the way from the start to where you stand. When you stand on the target, read it backwards.

## Questions that lead there

1. Show `question`. You stand on the start, 0. Which neighbour comes first, and what in the edge list decides that?
2. With only the edge list, how would you find the first unvisited neighbour of a vertex? How many edges would you read each time?
3. How could you store the edges so that you read only those of the vertex you stand on? Show `walk` at its start and look at the lists.
4. Step through `walk` to where 1 tries 0. Why must the walk skip 0?
5. Go on to vertex 2. Its only neighbour is visited. Where does the walk go now, and what happens to the route?
6. The walk is back on 0. How does it know which neighbour to try next, without starting its list again?
7. The walk stands on 5. It visited every vertex. Why are 1 and 2 not in the answer?
8. Which end of the route does the answer begin with?
9. Would a search for the shortest route give the same answer? Show `shortest`, then step through it.
10. Show `no-route`, then step through it. The route is empty. How do you know that no route leads to the target?
11. How many times can a vertex join the route? How many times is each place in a list tried?

## Traps

- **Returning the shortest route.** Ask: "Does the walk ever look for the fewest edges?" Let them run `shortest-trap`.
- **Returning the route from start to target.** Ask: "Which end does the answer begin with?" Let them run `dead-end-first`.
- **Never dropping dead ends.** Ask: "Is every vertex you visited on the route?" Let them run `dead-end-first`: the answer wrongly includes 1 and 2.
- **Trying the last neighbour first.** This happens when all the neighbours go on a stack and the last one added is taken first. Ask: "Which neighbour did the walk go to first?" Let them run `example-1`.
- **Storing each edge at one end only.** Ask: "Can you follow an edge from its second vertex?" Let them run `reverse-edge`.
- **Never marking a vertex as visited.** Ask: "What stops the walk going back the way it came?" Let them run `example-2`, where it never ends.

## Prerequisites

- Neighbour lists, with each edge stored at both of its ends.
- A stack: the last item added is the first one dropped.
- A list of true and false values, to mark what has been visited.
