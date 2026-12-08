## Pattern

Choose one item from each group, under a size limit, and keep the best total.

## Key insight

After some colors are handled, the rest of the problem only depends on the total weight so far. Many different picks can reach the same total, so you only need to remember which totals are reachable.

## Questions that lead there

1. If you have to pick one stone of a color, what decides which one is best?
2. Does the choice for an early color change how much room the later colors get?
3. How many picks are there if every color has two stones and there are fifty colors?
4. What would you need to remember about the colors you have already done?
5. If you only knew the reachable totals after each color, could you finish the job?
6. How do you go from one color's table to the next?

## Traps

- **Taking the lightest stone.** Ask: "Does the lightest stone always leave the least room?" Let them run `trap-lightest`.
- **Taking the heaviest stone that fits, in order.** Ask: "What does your first choice leave for the next color?" Let them run `trap-heaviest-first`.
- **A color with no stones.** Ask: "What should happen when a color has no stone at all?" Let them run `no-stone-for-a-color`.

## Prerequisites

- Filling a table one row at a time from the one before.
- Choosing one item from each group, and what makes that different from a plain knapsack.
