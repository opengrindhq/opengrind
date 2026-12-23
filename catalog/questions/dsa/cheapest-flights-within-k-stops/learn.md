## Pattern

Cheapest path with a limit on the number of edges: improve the costs one edge at a time (Bellman-Ford, stopped after `k + 1` rounds).

## Key insight

At most k stops means at most k plus one flights. The cheapest costs within one more flight can be worked out from the costs before it alone. So each round reads a copy, and adds exactly one flight.

## Questions that lead there

1. Show `question`. Which trip is the cheapest of all, and how many stops does it make?
2. How many flights does a trip with two stops take?
3. How would you find the answer with no cleverness? Show `every-route`, then step through it.
4. Two routes reach city 3. Why is the cheaper one no use here?
5. If two routes reach the same city with the same number of flights, do you need to keep both?
6. Suppose you know the cheapest cost to every city within one flight. How do you get the costs within two? Show `rounds`, then step to its second row.
7. In the last row, city 3 drops to 150. Can the flight to city 4 start from that 150? Step once more.
8. What would happen if each round changed the costs with no copy? Show `no-copy`, then step through it.
9. How many rounds do you need for k stops?

## Traps

- **Ignoring the stop limit.** The cheapest trip may make too many stops. Let them run `trap-stop-limit`.
- **Changing the costs with no copy.** One round then chains several flights. Let them run `trap-same-round-chain`.
- **Counting stops as flights.** A trip with k stops takes k plus one flights. Let them run `trap-one-stop-off`.
- **Keeping one cheapest cost for each city, whatever flights it used.** The cheap way to a city may have no flights left. Let them run `pricey-short-way`.
- **Following every route.** It is correct but far too slow when there are many flights. Let them run `large-dense`.

## Prerequisites

- A graph as a list of edges, each with a price.
- Keeping a cost for each city, and lowering it when a cheaper way is found.
- Why a city with no known trip needs a value larger than any real cost.
