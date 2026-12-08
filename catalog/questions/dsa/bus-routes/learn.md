## Pattern

Breadth-first search where each step is one bus ride, and the nodes are buses rather than stops.

## Key insight

Two buses are neighbours when they share a stop. Each new bus costs one more ride, and every bus reachable with k rides is handled before any bus that needs k + 1. So the first bus that serves the target gives the fewest rides. Indexing buses by stop means each stop is only expanded once.

## Questions that lead there

1. If you could only change buses at stops, what would one step of the search be?
2. Is it the stops or the buses you should count?
3. Which buses can you board straight from the source?
4. Once you are on a bus, which other buses can you change to, and what has that cost you?
5. In what order should you explore, so that the first answer you reach is the smallest?
6. What stops you from handling the same stop again and again?

## Traps

- **Assuming two rides are always enough.** Ask how many buses a chain of three needs. Let them run `chain-of-three`.
- **Boarding only the first bus at the source.** Ask what else the source serves. Let them run `dead-end-first`.
- **Taking the first bus found that serves the target.** Ask whether an earlier-listed bus is also the closest. Let them run `farther-bus-listed-first`.
- **Forgetting the same-stop case.** Ask what the answer is when you are already there. Let them run `same-stop`.

## Prerequisites

- Breadth-first search on a graph, and why it finds the fewest steps.
- Hash maps from a key to a list of values.
