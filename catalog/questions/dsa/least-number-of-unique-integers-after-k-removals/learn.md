## Pattern

Count the copies of each value, then greedily clear the values with the fewest copies.

## Key insight

A value disappears only when all its copies are gone, so its price is its number of copies. Every value cleared lowers the answer by one, whatever it cost. So the cheapest ones are the best buy.

## Questions that lead there

1. Show `question`. If you remove one 6, how many different values are left?
2. So when does a value really disappear?
3. How would you spend the removals one at a time? Show `one-at-a-time`, then step through it.
4. What does each removal look at again, and how much work is that for 100,000 numbers?
5. What does it cost to clear one whole value, and what do you gain?
6. Would you spend the removals on the largest piles? Show `largest-first`, then step through it.
7. Which piles would you clear instead? Show `smallest-first`, then step through it.
8. Why can you stop at the first pile you can't pay for?
9. What if a pile is exactly as big as the removals left?
10. Could any other plan clear more values with the same removals?

## Traps

- **Counting each removal as one value gone.** Ask: "Does one removal make a value vanish if it still has copies?" Let them run `one-per-removal-trap`.
- **Clearing the most common value first.** Ask: "What does the most common value cost, next to the rarest one?" Let them run `most-frequent-trap`.
- **Missing the exact fit.** Ask: "If a value has exactly as many copies as removals left, can you clear it?" Let them run `exact-fit-trap`.

## Prerequisites

- Counting how often each value appears, with a hash map.
- Sorting a list of numbers.
