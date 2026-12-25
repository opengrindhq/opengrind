## Pattern

Dynamic programming over remainders: keep the largest sum for each remainder, and update all three with each number.

## Key insight

Two sums with the same remainder stay on the same remainder whatever is added to both, and the larger one stays ahead. So only the largest sum for each remainder is worth keeping.

## Questions that lead there

1. Show `question`. What must be true of a sum for it to count?
2. How would you find the best sum with no cleverness at all? Show `every-subset`, then step through it.
3. How many choices is that for 40 numbers, and for 40,000?
4. Look at the "leaves" column. Which remainders can a sum leave?
5. Two choices add up to 5 and 8, and both leave 2. Show `same-remainder` up to the added rows. After the same numbers are added to both, can the 5 ever end up ahead?
6. So how many sums do we need to keep, and which ones? Now show the crossed-out column.
7. Before any number is taken, which remainders can you really reach?
8. A new number arrives. What happens to each of the three sums if you take it, and if you don't? Show `records`, then step through it.
9. Why does the picture keep the top row unchanged while the bottom row fills?

## Traps

- **Dropping one number greedily.** Ask: "Is removing one number always cheaper than removing two?" Let them run `trap-greedy-single`.
- **Starting every remainder at zero.** Ask: "Which sums can you really make with no numbers chosen?" Let them run `trap-zero-start`.
- **Updating the three sums in place.** Ask: "Could this number be added twice?" Let them run `example-2`.

## Prerequisites

- Remainders, and what adding a number does to one.
- A single pass over an array.
- Copying a small array before changing it.
