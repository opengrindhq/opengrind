## Pattern

Greedy by contribution: count how often each item is added, sort by that count, and match large values with large counts.

## Key insight

A city's value is added once for each road that ends there. So the total is value times road count, summed over the cities. A bigger value earns more at the city with the bigger count.

## Questions that lead there

1. Show `question`. If a city has three roads, how many times does its value go into the total?
2. How would you find the best total with no cleverness at all? Show `every-order`, then step through it. Which city's value is added twice?
3. How many assignments are there for 12 cities?
4. Does the number of roads at a city depend on the values? Show `count-roads`, then step through it.
5. Can you now write the total without mentioning roads one by one?
6. Show `trade` at its first stage. City 0 holds 5 and city 1 holds 2. What do they add together?
7. Let them trade. What is lost, what is gained, and how many times each?
8. What if the two cities had the same number of roads?
9. So in what order should the values be handed out? Show `hand-out`, then step through it.
10. Why can the city with no roads take the 1?

## Traps

- **Handing the values out backwards.** Ask which city's value is added most often. Let them run `star-hub`.
- **Giving large values in the order the roads are listed.** Ask what the list order says about road counts. Let them run `increasing-path`.
- **Counting each road at one end only.** Ask how many values one road adds. Let them run `first-end-trap`.
- **A 32-bit total.** Ask how large the total gets with 50,000 cities around one hub. Let them run `star-large`.

## Prerequisites

- Counting with an array, one slot for each city.
- Sorting items by a key.
