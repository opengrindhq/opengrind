## Pattern

Build an answer for every amount from zero up, where each amount reuses the answers for smaller amounts, and the same item may be used again.

## Key insight

The cheapest way to buy exactly x kg ends with one packet. Remove it, and what remains is the cheapest way to buy a smaller weight. So each weight only needs to try each packet once as its last one.

## Questions that lead there

1. How many combinations of packets are there for a weight of 1000? Is trying them all practical?
2. If you knew the cheapest price for every weight below x, how would you price x?
3. What is the last packet in a cheapest purchase of x kg, and what is left before it?
4. Can the same packet type appear twice in that purchase? Should it be allowed?
5. What order should you fill the weights in so every smaller answer is ready when you need it?

## Traps

- **Using each packet type once.** Ask: "Can you buy two of the same packet here?" Let them run `reuse-trap`.
- **Greedy by price per kilo.** Ask what the cheapest-per-kilo packet leaves behind. Let them run `ratio-greedy-trap`.
- **Reading -1 as a price.** Ask what -1 means in the list. Let them run `unavailable-trap`.
- **Odd weights.** When a weight can't be reached, the answer is -1, not 0. Let them run `odd-weight-no-answer`.

## Prerequisites

- Simple loops and arrays.
- Recognising a smaller version of the same problem, at least informally.
