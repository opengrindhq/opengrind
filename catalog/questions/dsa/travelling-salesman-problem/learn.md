## Pattern

Dynamic programming over subsets. The state is the set of cities visited so far plus the city you are standing in.

## Key insight

Two partial routes that visited the same cities and stand in the same city have the same options from there. The cost of the rest of the tour does not depend on how they got there, so only the cheaper one needs to be kept.

## Questions that lead there

1. How many tours are there from city 0 when there are 16 cities?
2. Take two partial routes that cover the same cities and end in the same place. Does the rest of the trip depend on how each one got there?
3. So what is worth remembering about each partial route?
4. How could you write down a set of cities compactly, so it can index a table?
5. Once every city has been visited, what is still left to pay?

## Traps

- **Forgetting the leg home.** Ask: where does the tour have to end? Let them run `two-cities`.
- **Always stepping to the nearest city.** Ask: what does the cheapest next step cost later? Let them run `greedy-trap`.

## Prerequisites

- Reading a cost matrix as directed legs.
- Setting, testing and clearing single bits of a number.
- Spotting repeated work across different orders of the same items.
