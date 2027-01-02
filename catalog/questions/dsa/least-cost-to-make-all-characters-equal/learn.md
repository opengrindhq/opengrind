## Pattern

Greedy on neighbouring pairs: each place where neighbours differ is priced alone, and the prices are added up.

## Key insight

A flip from either end changes whether neighbours match only at the place where it stops. So every place where neighbours differ needs its own flip, and it can take the smaller price.

## Questions that lead there

1. Show `question`. What would a string that needs no flips look like?
2. Show `one-flip` up to the bracket. Two equal neighbours are both flipped. Are they still equal? What about two different ones?
3. So which neighbours does this flip affect? Now show the edge.
4. Where must a flip stop, if we want to fix two neighbours that differ? Which two flips can do it?
5. Suppose a flip from the left end and one from the right end overlap. What happens to the shared part?
6. So some character can stay as it is. What would you pay for each choice? Show `every-keeper`, then step through it.
7. Read one column from top to bottom. How many different prices are in it?
8. Does the choice at one place change the price at another? Show `smaller-price`, then step through it.
9. Could any plan cost less than this total?

## Traps

- **Flipping only from the left end.** Ask: "Near the right end, which flip touches fewer characters?" Let them run `end-gap-trap`.
- **Charging `n - i` for the flip from the right end.** That flip starts at `i + 1`, so it costs `n - i - 1`. `end-gap-trap` catches this too.
- **Paying where neighbours are equal.** Let them run `already-equal`, which needs no flip at all.
- **A 32-bit total.** Ask how large the sum gets when every pair of neighbours differs. `alternating-long` goes past 2^31.

## Prerequisites

- Walking a string and comparing neighbours.
- Saying why a greedy choice is safe, at least informally.
