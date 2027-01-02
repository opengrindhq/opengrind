## Pattern

Sorting by a key: rank the positions by one list, then use them to read another. Stop after the first k.

## Key insight

A position leads to both the temperature and the name. So rank the positions, hottest first, and read the names at the first k. Neither list has to move.

## Questions that lead there

1. Show `question`. Which list decides the order, and which list do you return values from?
2. How would you find the three names by hand? How many times do you look at the cities?
3. What happens to that count with 100,000 cities, when k is 100,000 too?
4. One sort can replace those rounds. If you sort the temperatures alone, how do you know which name goes with the first one?
5. Could you look a temperature up by its city's name? What if two cities have the same name?
6. What does every city have that no other city shares, and that leads to both lists?
7. So what should the sort move? Show `ranking`, then step through it. Ask which positions stay before you show the crosses.
8. Why can't a crossed-out city be one of the k hottest?
9. Suppose you have the right k cities. Does it matter how you list them? Show `input-order`, then step through it.
10. What does the sort cost, and does a small k make it any cheaper?

## Traps

- **Listing the chosen cities in input order.** Ask: "Is the first name in your answer the hottest city?" Let them run `input-order-trap`.
- **Looking temperatures up by name.** Ask: "What does your map hold when two cities are called rome?" Let them run `duplicate-names`.
- **Sorting from coolest to hottest.** Ask: "Which end does a sort start from when you give it no direction?" Let them run `single-hottest`.
- **Sorting the temperatures alone.** Ask: "Which name goes with the first temperature now?" Let them run `rising`.

## Prerequisites

- Sorting a list by a rule of your own, in either direction.
- Reading two lists at the same position.
