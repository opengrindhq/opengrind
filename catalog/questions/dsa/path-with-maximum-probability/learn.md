## Pattern

Dijkstra's algorithm with multiplied chances: take the route with the highest chance so far, then try its last node's links.

## Key insight

No link has a chance above 1, so a route never gains by growing. Take the highest chance among all the waiting routes. No other route can grow into a better way to that node, so its chance is final. Try its links once, and repeat until the end node is taken.

## Questions that lead there

1. Show `question`. What is the chance of the direct link? What is the chance of the long way round?
2. If you extend a route by one more link, what can happen to its chance?
3. Suppose you write down the best chance known for each node. When does a link let you raise one?
4. Is trying every link once enough? Show `sweeps`, then step through it. Why does node 2 have to be corrected?
5. What work was wasted there? When would you like to pass a node's chance on?
6. Could you just follow the strongest link from each node? Show `strongest-link`, then step through it. What did the walk fail to compare?
7. Show `settle` and take the first step. Two routes are waiting, at 0.25 and 0.5. Which one can't be beaten any more, and why?
8. Step on. The end node has 0.15 in the heap. Why don't we stop there?
9. An entry of 0.25 comes out for node 1, which is already finished. What should happen to it?
10. Finish `settle`. Why is it safe to stop when the end node is taken?

## Traps

- **Following the strongest link at each step.** Ask: "Is the single best first link always part of the best route?" Let them run `greedy-trap`.
- **Going through the links only once.** Ask what happens when a link is listed before the link that feeds it. Let them run `one-pass-trap`.
- **Stopping when the end node first gets a chance.** Ask whether a better route could still be waiting. Let them run `example-4`.
- **Forgetting that links go both ways.** Ask whether a link `[3, 0]` can be used from node 0. Let them run `reverse-direction`.
- **Returning the last chance taken when there is no route.** Ask what the answer is if the heap runs empty. Let them run `no-path`.

## Prerequisites

- Graphs given as lists of links for each node.
- Multiplying chances of independent events.
- Heaps: what it means to take the highest item first, and what that costs.
