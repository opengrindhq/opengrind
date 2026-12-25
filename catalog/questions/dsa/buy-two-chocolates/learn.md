## Pattern

Running extremes: when only the smallest few prices can matter, keep those in slots and read the list once.

## Key insight

Swapping one price of a pair for a lower one always cuts the cost. So no pair costs less than the two smallest prices, and one pass can find them.

## Questions that lead there

1. Show `question`. Which two chocolates would you buy, and what is left of the 10?
2. How would you be sure, with no cleverness at all? Show `every-pair`, then step through it.
3. Four prices made six pairs. About how many pairs do 50 prices make?
4. Show `swap-down` up to the first pair, 9 and 6. What happens to the cost if we swap 9 for a lower price?
5. Step to the first swap. Which price stayed, and which one dropped?
6. Step to the end of `swap-down`. When is there no swap left to make?
7. What would you have to remember to find those two prices in one read of the list?
8. Show `keep-two`, then step through it. When 2 arrives, where does the 4 go?
9. What does the orange line mean, and can it ever go up?
10. The cheapest pair costs more than your money. Do you need to look at any other pair? Show `no-fit`, then step through it.

## Traps

- **Losing the old smallest price.** Ask: "When a lower price arrives, where does the old smallest go?" Let them run `example-1`.
- **Trusting the list order.** Ask: "Do the first two chocolates have to be the cheapest?" Let them run `first-pair-trap`.
- **Buying one chocolate twice.** Ask: "How many chocolates have that price?" Let them run `same-item-twice`.
- **Refusing an equal price.** Ask: "Two chocolates have the same price. Can you buy both?" Let them run `equal-prices-exact`.
- **Forgetting the case where no pair fits.** Ask: "What do you still have if you buy nothing?" Let them run `two-too-dear`.

## Prerequisites

- Reading a list once while keeping the smallest price so far.
- A loop inside a loop, to visit every pair.
