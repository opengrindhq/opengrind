## Pattern

Fill a limit with the best pieces first, where pieces can be cut. The ranking is by value per unit of weight, not by value or by weight alone.

## Key insight

One unit of room is worth the most when it holds the item with the best value per unit. Taking items in that order, and cutting only the last one, can't be beaten. Any other order leaves some unit of room in a worse item when a better one was available.

## Questions that lead there

1. If the knapsack holds one unit, which item do you want that unit to come from?
2. Two items fit, but only one whole. Which one do you take, and why does its weight matter as much as its value?
3. If you always take the item with the most total value, can a light, rich item lose its room to a heavy one?
4. What if you could split items? Which part of an item is the best use of the room left over?
5. Once you have an order, what do you do when the next item only partly fits?
6. Why is it safe to never come back to an item once you have passed it?

## Traps

- **Taking the most valuable item first.** Ask: "Which item gives the most for each unit of its weight?" Let them run `value-trap`.
- **Taking the lightest item first.** Ask: "What does the light item leave for the heavy one?" Let them run `lightest-first-trap`.

## Prerequisites

- Sorting with a custom key.
- Dividing values by weights and comparing the results.
- Keeping a running total while stopping at a limit.
