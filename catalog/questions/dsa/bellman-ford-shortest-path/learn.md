## Pattern

Cheapest paths from one place when a cost can be negative: relax every edge, pass after pass (Bellman-Ford), and use one extra pass to detect a negative cycle.

## Key insight

With no negative loop, a cheapest path needs no city twice, so it has at most one route fewer than there are cities. Each pass over all the routes makes the cheapest paths right for one more route. If costs still fall after that many passes, a loop is negative.

## Questions that lead there

1. Show `question`. What is the cheapest way to city 2, and is it the direct one?
2. Could you finish the cheapest waiting city first, and never change it again? Show `finished-early`, then step through it.
3. What about the last route broke that plan?
4. So if any cost may still fall, what should one route be allowed to do? Show `lower-costs`, then step until city 2 gets its first cost.
5. Why did the first two routes in the list do nothing?
6. City 3 gets a cost of 7. Is it right? Step on and see.
7. After one whole pass, which cities can you be sure of? And after two? Show `passes`, then step through it.
8. How many routes can a cheapest path have, if it visits no city twice? So how many passes are enough?
9. What would it mean if one more pass still lowered a cost?
10. A negative loop counts even where the source can't go. How would you start the passes so that every city is checked? Show `any-loop`, then step through it.

## Traps

- **Finishing a city for good the first time it is taken.** Ask: "Could a route you haven't tried yet make city 1 cheaper?" Let them run `negative-edge-trap`.
- **Looking for a loop only from the source.** Ask: "Does the rule care whether the source can reach the loop?" Let them run `unreachable-loop-trap`.
- **Stopping after one pass.** Ask: "What if the routes are listed in the opposite order to the path?" Let them run `example-4`.
- **Adding to the value for no way in.** A city with no known cost has nothing to pass on. Ask what a route out of it could do. Let them run `unreachable-negative-route`.
- **Taking any loop for a negative one.** Only the sum round the loop counts. Let them run `positive-loop`.

## Prerequisites

- A graph as a list of one-way edges, each with a cost.
- Keeping a best value for each item, and lowering it when a better one turns up.
- Why a path that visits no city twice has fewer routes than there are cities.
