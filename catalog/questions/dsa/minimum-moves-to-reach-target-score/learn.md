## Pattern

Work backwards from the target with a greedy choice: undo one move at a time, and undo a doubling at the first even number while one is left.

## Key insight

A doubling saves more the larger the number it doubles, so the limited doublings belong as close to the target as possible. Going backwards, that means halving an even number at once. An odd number must lose 1 first, because doubling never gives an odd number.

## Questions that lead there

1. Show `question`. How would you reach 7 with one doubling? How many moves did it take?
2. How would you find the fewest moves with no cleverness at all? Show `spread`, then step through it.
3. Why does the grid have two rows? Is reaching 4 in the upper row the same as reaching it in the lower one?
4. How many cells could that be when the target is a billion?
5. What does doubling 1 save, compared with adding 1? What does doubling 3 save? Show `late-double`, one row at a time.
6. So where should a limited number of doublings go?
7. Start from the target, then. The counter shows 7. Which move came last, and how do you know?
8. Now it shows 6, and a doubling is left. If you subtract instead, how many subtractions until you can halve again? Is that ever better?
9. What is left to do once the doublings run out? Show `walk-back`, then step through it.
10. The target is 8, with one doubling. What goes wrong if we halve every even number? Show `blind`, then step through it.
11. About how many steps does the right walk take for a target of a billion?

## Traps

- **Halving without counting the doublings.** Ask: "How many doublings does this route use, and how many do we have?" Let them run `trap-one-doubling`.
- **Doubling as early as possible.** Ask: "What does doubling 1 save, compared with adding 1?" Let them run `example-1`.
- **Halving an odd number and rounding.** Ask: "Doubling 5 gives 10. So how did the counter get to 11?" Let them run `example-2`.
- **Adding the whole remaining number at the end.** Ask: "What does the counter show before any move?" Let them run `example-3`.
- **Counting the last adds one at a time.** Ask: "How often does that loop run for a billion with no doublings?" In Python it runs out of time. Let them run `limit-no-doublings`.

## Prerequisites

- Odd and even numbers, division and remainder.
- Breadth-first search, to see why the forward search is correct but slow.
