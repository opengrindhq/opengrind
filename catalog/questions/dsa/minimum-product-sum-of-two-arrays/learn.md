## Pattern

Greedy pairing of two lists, proved by an exchange argument: swap two pairs and see the total never gets worse.

## Key insight

Only which value of `a` meets which value of `b` matters, not where the pair sits. If a larger `a` value meets a larger `b` value somewhere, swapping those two `a` values changes the total by `(x' - x) * (y' - y)` in the right direction: it can only drop or stay the same. Keep swapping and you end with the smallest `a` on the largest `b`, the next smallest on the next largest, and so on. So sort `a` up, sort a copy of `b` down, and multiply position by position. Use a 64-bit total.

## Questions that lead there

1. How many orders of `a` are there for 4 values? For 100,000?
2. Look at the largest value in `b`. Which value of `a` would you want next to it, and why?
3. Pick two positions. Their `a` values are `x < x'` and their `b` values are `y < y'`. Which way of pairing them gives the smaller sum of two products?
4. What is the difference between the two ways? Can it ever be negative?
5. If no pair of positions can be improved by a swap, what does the whole pairing look like?
6. Do you have to move `b` to build that pairing, or only look at its values?

## Traps

- **Same direction.** They put both lists in rising order and pair them, which builds the largest total. Ask: "Should the biggest value of a meet the biggest value of b?" Run `worst-order`.
- **Using b as given.** They put a in rising order and pair it with b in its given order, forgetting b is not in any order. Ask: "Which b value gets the smallest a value here?" Run `b-unsorted`.
- **A 32-bit total.** The pairing is right but the sum goes in a 32-bit int and wraps past about two billion. Ask: "How big can the total get at the limits?" Run `overflow-small`.

## Prerequisites

- Sorting a list, up or down, and its cost.
- Integer sizes: when a sum needs 64 bits.
- Arguing a greedy choice is safe by swapping two items.
