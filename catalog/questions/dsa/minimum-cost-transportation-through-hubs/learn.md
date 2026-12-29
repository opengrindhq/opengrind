## Pattern

Minimum-cost flow by successive shortest paths: turn every limit into a link, find the cheapest route with room, send what its tightest link allows, open the same room backwards at the negative cost, and repeat.

## Key insight

A unit sent early isn't fixed. Going backwards over a link takes a unit off it and gives its cost back, so a later route can move earlier units when that is cheaper.

## Questions that lead there

1. Show `question`. If only one unit had to be sent, which route would it take, and what would it cost?
2. What is the simplest plan for all six units? Show `cheapest-first`, then step to the end.
3. It pays 27, but 17 is possible. Which units cost the most, and why did they end up there?
4. Which supplier would lose less by using hub 1?
5. Hub 0 is full and supplier 1 has a unit to send. Show `swap`, first the straight way. What does it cost?
6. Now supplier 0 gives up one place in hub 0. Which costs are added, and which one is taken off? Show the swap.
7. In a search, what should it cost to go from hub 0 back to supplier 0? How far can that go before there is nothing left to take back?
8. A search checks room on links. Where is the hub's own limit? Show `links`, and ask what the link inside a hub is for.
9. Show `rounds`, and step to the end. What limits each of the three routes?
10. Some links now have a negative cost. Which shortest-path method still works?
11. The search finds no route and some demand is unmet. What do you return?
12. After each step, could the same number of units be sent for less?

## Traps

- **Never moving an earlier unit.** Ask: "Supplier 0 took three places in the cheap hub. Can a later route change that?" Let them run `two-hubs` without the opposite links: it returns 27, not 17.
- **Paying again to take a unit back.** The opposite link's cost must be negative. Ask: "If that unit no longer uses the link, who pays for it?" Let them run `two-hubs`.
- **Forgetting the hub's limit.** Let them run `hub-capacity-trap`. The cheap hub has room for 3 of the 5 units.
- **Putting the hub's limit on each link out of it.** Two links out of one hub would each get the full limit. Ask: "How many units can pass through the hub in total?" Let them run `split-across-hubs`.
- **Returning the cost of a plan that falls short.** Let them run `example-2`. Only 4 of the 5 units can be sent.

## Prerequisites

- Shortest paths with negative costs: Bellman-Ford with a queue.
- Maximum flow: room left on a link, and the opposite link that takes units back.
