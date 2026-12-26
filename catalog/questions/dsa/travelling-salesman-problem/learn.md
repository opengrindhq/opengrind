## Pattern

Dynamic programming over subsets. A state is the set of cities visited so far and the city you stand in. The set is stored as a bitmask.

## Key insight

Two routes that visited the same cities and stand in the same city can finish in exactly the same ways. The cost of the rest doesn't depend on how they got there, so only the cheaper one needs to be kept.

## Questions that lead there

1. Show `question`. Which legs make up the blue tour, and what does it cost?
2. Does it matter which city we call the start?
3. How would you find the cheapest tour with no cleverness at all? Show `every-order`, then step through it.
4. In that picture, compare the third order with the pink one. Could the third order ever win? Why not?
5. How many orders are there for 16 cities?
6. So what is the least you must remember about a route, to know how it can finish?
7. Show `visited-sets`, then step through it. Why are some boxes dots?
8. Stop where two routes land in one box. Which one do we keep, and why is dropping the other safe?
9. Why is a row final by the time we take it?
10. Every city is visited. What is still left to pay? Show `leg-home`, then step through it.
11. How could one number stand for a set of cities, so it can index the table?

## Traps

- **Always stepping to the nearest city.** Ask: "What does the cheapest next leg cost you later?" Let them run `greedy-trap`.
- **Forgetting the leg home.** Ask where the tour has to end. Let them run `two-cities`.
- **Adding the leg home only to the cheapest route.** Ask whether the cheapest route always has a cheap way home. Let them run `example-1`.
- **Adding costs in a 32-bit integer.** Ask how large a tour of 16 cities can get. Let them run `full-16`.

## Prerequisites

- Reading a grid of costs, where the two directions can differ.
- Setting and testing single bits of a number.
- Dynamic programming: solving small cases once and building on them.
