## Pattern

Prefix sums counted in two hash maps, one for each side of a position that sweeps from left to right.

## Key insight

One change leaves every left sum before it alone, and moves every sum after it, and the total, by the same amount. So the old sums are enough, if each side is asked for its own number.

## Questions that lead there

1. Show `question`. What are the two sums at this cut? What must the left sum be, compared with the total?
2. How would you find the best change with no cleverness at all? Show `recount`, then step through it.
3. How many additions is that for 100,000 numbers?
4. When you change one number, which left sums include it? Show `what-moves`, then step through it.
5. By how much does each orange sum move? What about the total?
6. After the change, what must a blue sum equal?
7. An orange sum hasn't moved yet. What must it be now, so that it is right after the move?
8. What would you keep, so that you can count the matching sums in one step?
9. When the change moves one position to the right, which split point changes side?
10. So how much work is left for each change? Show `sweep`, then step through it.
11. What do you do when the new total is odd?

## Traps

- **Asking both sides for the same number.** Only the sums after the change move. Let them run `pair-no-change`.
- **Forgetting that no change is allowed.** The best can be the array as it is. Let them run `example-2`.
- **Rounding half of an odd total.** No split point can share an odd total. Let them run `pair-no-change`.
- **Counting the whole array as a left part.** The right part would be empty. Let them run `all-zeros-k-zero`.
- **Moving the split point after the lookup.** Split point i stops just before the changed number, so it is already behind. Let them run `example-4`.

## Prerequisites

- Prefix sums: the sum of the first p numbers, for every p, in one pass.
- Counting how often a value occurs with a hash map.
