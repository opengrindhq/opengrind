## Pattern

Find the cheapest path, where the number of edges is limited, by improving costs one edge at a time.

## Key insight

The stop limit counts flights. After j flights, each city has a best cost, and adding one more flight only needs the costs from the step before. Copying the costs at the start of each round keeps every round to exactly one more flight.

## Questions that lead there

1. Which trips are allowed? Count the flights in a trip with two stops.
2. How many routes are there if you try them all, and how fast does that grow?
3. After one flight, which cities can you reach, and at what cost?
4. If you add one more flight to every trip you know, what do the costs look like?
5. If you update a cost in the middle of a round, can a later flight in the same round use it?
6. How many rounds do you need for k stops?

## Traps

- **Ignoring the stop limit.** The cheapest trip may take too many stops. Let them run `trap-stop-limit`.
- **Updating costs in place.** A round then chains several flights. Let them run `trap-same-round-chain`.
- **Counting stops as flights.** A trip with k stops has k plus one flights. Let them run `trap-one-stop-off`.
- **Keeping one cheapest cost per city, without the flights used.** The cheap way to a city may have no stops left. Let them run `pricey-short-way`.
- **Searching every route.** It is correct but far too slow on a dense network. Let them run `large-dense`.

## Prerequisites

- Graphs as lists of edges, with a price on each one.
- Shortest-path ideas: a cost to each city, improved when a cheaper way is found.
- Why an unreachable city needs a value larger than any real cost.
