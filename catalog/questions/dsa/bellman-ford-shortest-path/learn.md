## Pattern

Find the cheapest cost from one point to every other point when some routes can lower your total, and report when the cost has no bottom.

## Key insight

A cheapest path that never repeats a city has at most one route fewer than the number of cities. So a fixed number of full passes over every route settles every cost that can be settled. If a pass still lowers a cost after that, a loop of routes is making the cost fall forever.

## Questions that lead there

1. How many routes can a cheapest path use if it never visits a city twice?
2. If you pass over every route once, which costs are final? What about after two passes?
3. Why can a city's cost still change after you have already looked at it?
4. What does a cost that keeps falling after many passes tell you about the routes?
5. A loop the source can't reach still breaks the rule. How could you start the passes so every city is checked?
6. Why must a route into a city with no known cost be skipped?

## Traps

- **Finishing a city the first time it is reached.** Ask: "Could a route you haven't taken yet make city 1 cheaper?" Let them run `negative-edge-trap`.
- **Checking only the cities the source reaches.** Ask: "Does the rule care whether the source can reach the loop?" Let them run `unreachable-loop-trap`.

## Prerequisites

- Graphs as lists of routes with direction.
- Reasoning about how many steps a shortest path can take.
- Lists and loops over them.
