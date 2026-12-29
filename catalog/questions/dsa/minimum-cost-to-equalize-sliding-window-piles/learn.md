## Pattern

A fixed window that slides one place at a time, where each answer depends on the middle of the window's sorted order. A Fenwick tree over the heights keeps the counts and sums that one pile can update.

## Key insight

The cheapest common height is the middle pile, the median, because it lies inside every pair of piles matched from the outside in. Its height and the cost on each side of it are both questions about all piles up to some height.

## Questions that lead there

1. Show `question`. If all five orange piles must meet at one height, what does each pile pay?
2. Take only the shortest and the tallest pile. Where should those two meet? Does it matter where between them? Show `pairs` up to the outer pair.
3. Now add the next two. Is there a height that is cheapest for both pairs? And the pile left over? Show the rest of `pairs`.
4. What if the window has an even number of piles, with two in the middle?
5. How would you price every window with no cleverness at all? Show `every-window`, then step through it.
6. Would the average do as well? Let them guess, then show `average-trap`.
7. When the window moves one place, how many of its piles change? How much of the sorting was needed?
8. To price a window from its level, do you need each pile? What is enough to know about the piles at or below the level, and about the rest?
9. So we ask about all piles up to a height, again and again, while piles come and go. Show `blocks`. Which blocks add up to the first six heights? Which ones change when a pile of 5 comes in?
10. Show `slide` and step through it. What happens to the pile that leaves?
11. How can the blocks tell you the height of the middle pile? Show `walk-to-middle`, and ask at each step: skip this block, or stay below it?
12. Show `price`. Work out both sides of the first window before stepping.

## Traps

- **Levelling to the average.** Ask: "One pile is far taller than the rest. Should they all climb towards it?" Let them run `mean-trap`: the average costs 12, the middle pile 9.
- **Leaving the old pile in the count.** Ask: "The window has moved on. How many piles does your record hold?" Let them run `example-1`: the second cost comes out as 12, not 7.
- **A rank one too low.** Half of k, rounded down, misses the middle when k is odd. Let them run `rising-windows`: every cost comes out as 3, not 2.
- **Carrying one window's changes into the next.** Each window starts from the original heights. Let them run `rising-windows` with the piles changed in place: the costs climb to 5.
- **One window too few.** Ask how many windows there are when k equals n. Let them run `whole-row`.

## Prerequisites

- Sliding a fixed-size window across a list.
- Prefix sums.
- Powers of two, and how a Fenwick tree steps from block to block.
