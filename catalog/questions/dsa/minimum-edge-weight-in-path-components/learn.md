## Pattern

Follow a chain from its one beginning, keeping a running minimum, when every node has at most one edge in and one edge out.

## Key insight

A route begins at the one stop with a road out and no road in. From there each stop leaves only one way to go. So one walk covers the whole route, and each road is walked once.

## Questions that lead there

1. Show `question`. The roads are listed in any order. Which stops begin a route, and how did you tell?
2. Stand at one stop. How would you find the road that leaves it, with only the list?
3. What does that cost when there are 100,000 stops and you search again after every move?
4. How many roads can leave one stop? So how much would you need to remember for each stop?
5. Show `record`, then step through it. Why does no road ever overwrite another?
6. What is true of a route's first stop, and of no other stop on that route?
7. Show `beginnings`, then step through it. Before each step, ask whether a route begins at this stop, and why.
8. What would a walk from stop 2 report, and what would it miss?
9. Show `walk`, then step through it. When does `low` change, and when does the walk stop?
10. How many times is each road walked, over all the routes together?
11. Why do the reports need no sorting?

## Traps

- **Keeping only the first road's toll.** Ask: "Could a later road be cheaper?" Let them run `first-edge-trap`.
- **Leaving out the last road.** Ask: "Which toll have you not compared yet when you reach the final stop?" Let them run `min-at-end`.
- **Walking from every stop with a road out.** Ask: "Does a route really begin here, or did it begin earlier?" Let them run `rising-chain`.
- **Reporting a stop with no roads.** Ask: "Is one stop on its own a route?" Let them run `no-edges`.
- **Reading toll 0 as no road.** Ask: "Can a real road be free?" Let them run `zero-weights`.
- **Reporting in the order the roads are listed.** Ask: "What order must the reports be in?" Let them run `unsorted-starts`.

## Prerequisites

- Reading a list of edges, each with two ends and a weight.
- Using an array as a lookup by node number.
- Keeping a running minimum in a loop.
