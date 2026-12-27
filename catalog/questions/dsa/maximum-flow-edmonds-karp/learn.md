## Pattern

Maximum flow with augmenting paths: search for a shortest route with room, send what its tightest link allows, open the same room backwards, and repeat. With breadth-first search this is Edmonds-Karp.

## Key insight

A route chosen early isn't final. Going backwards over a link takes units back from it, so a later route can correct an earlier one.

## Questions that lead there

1. Show `question`. If you had only one route, what decides how many units fit on it?
2. What is the simplest plan with many routes? Show `one-way`, then step to the end.
3. It stops at 4. Which link is full, and which route filled it?
4. Which of nodes 1 and 2 has another way to the sink?
5. So who should give up some of link 3 → 5? Show `swap`, first the network before.
6. Now show the network after. How many units reach node 3, before and after? Does the sink lose anything?
7. In a search, what would it mean to go from node 3 back to node 1? How far can that go before there is nothing left to take back?
8. After sending 3 units from node 1 to node 3, which two numbers must the code change?
9. Show `rounds`, and step to the third route. Which link limits it?
10. Step to the last search. Which nodes did it reach, and what is true of every link leaving that group?
11. Could any other plan get more units across those links?
12. Why look for the shortest route and not just any route?

## Traps

- **Never taking units back.** Ask: "Your first route filled link 3 → 5. Can a later route change that?" Let them run `example-4`. If they search depth first, `diamond-trap` breaks it too.
- **Trusting shortest routes to avoid the problem.** Ask: "Is the shortest route always part of the best plan, with that many units on it?" Let them run `example-4` without the line that opens room backwards.
- **Sending what the first link allows.** Ask: "Can every later link on the route carry that much?" Let them run `narrow-chain`.
- **Setting the opposite room instead of adding to it.** Two nodes can have a link each way, and a link can be used twice. Ask: "What was in that cell before?" Let them run `links-both-ways`.

## Prerequisites

- Breadth-first search, and reading a route back from where each node was reached.
- A matrix that holds the links of a graph.
