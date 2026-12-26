## Pattern

Greedy after sorting: pay from one end and take free from the other, in one pass for each total.

## Key insight

Every plan makes the same number of purchases, so every plan pays for the same number of candies. The minimum pays for the cheapest ones, and the maximum for the most expensive ones. Paying from one end and taking free from the other reaches both.

## Questions that lead there

1. Show `question`. One purchase uses up how many candies when k is 1?
2. How would you find the least total with no cleverness at all? How many plans is that?
3. Take eight candies with k = 2. Show `any-plan` up to the last purchase. How many purchases did it take?
4. Could another choice of candies need more purchases, or fewer?
5. So what can you change about a plan, and what can't you?
6. If you must pay for exactly three candies, which three cost the least? Show the rest of `any-plan`.
7. Those candies must still be left when you want to pay for them. So which ones should go free?
8. What would you do to the list once, so both kinds are easy to find? Show `walk`, then step through the upper row.
9. What happens when fewer than k others are left?
10. What changes for the maximum? Step through the lower row of `walk`.
11. What if the costs stay in the shop's order? Show `shop-order`, then step through it. Which candy was paid for by mistake?

## Traps

- **Leaving the costs in the order given.** Ask: "Is the first candy in the list the cheapest?" Let them run `unsorted-trap`.
- **Stopping when a full purchase no longer fits.** Ask: "Who gets the candies that are left?" Let them run `leftover-trap`.
- **Taking the cheap candies free for the minimum.** Ask: "Which candies would you rather not pay for?" Let them run `example-1`.
- **Expecting something free when k is 0.** Ask: "How many candies does one purchase use up now?" Let them run `example-3`.

## Prerequisites

- Sorting a list of numbers.
- Reading a list from both ends.
- Saying why a greedy choice is safe, at least informally.
