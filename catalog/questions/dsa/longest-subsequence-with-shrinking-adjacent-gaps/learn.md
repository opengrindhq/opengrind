## Pattern

Dynamic programming over the last value and the last gap. Each box holds the longest chain that ends on a value and can still take a given next gap.

## Key insight

What may follow a chain depends only on its last value and its last gap. So for each value and each next gap, keep only the longest chain that can take that gap.

## Questions that lead there

1. Show `question`. You have kept a few numbers. What decides whether you may keep the next one?
2. So how much of the chain do you have to remember?
3. Suppose we keep the longest chain for every last pair. How would you fill in one pair? Show `last-pairs`, then step through it.
4. Stop at 7 then 10. Why can't the 8 come before them?
5. How much work is that for 10,000 numbers?
6. The values only go up to 300. How many different gaps can there be?
7. A chain ends with a gap of 2. Which next gaps can it take? And a number on its own?
8. What would you like to look up when you add 10 after 7? Show `next-gap`, then step through it.
9. Row 7 holds a chain of 2. Why does adding 10 use the 1 instead?
10. The second 8 has a row already. What happens to the numbers in it?

## Traps

- **Refusing equal gaps.** Ask what happens when two gaps in a row are the same. Let them run `equal-gaps-run`: the strict version returns 3, not 5.
- **Comparing the gaps the wrong way round.** The gaps then grow instead of shrink. `typical-mix` catches it.
- **Counting a chain only under its exact last gap.** A chain with a last gap of 4 can take a next gap of 3 too. Let them run `example-1`: only 2 numbers are kept, not 4.
- **Taking every number that fits.** Keeping 5 and 2 at once shuts out the better chain. `example-1` catches this too.
- **Filling the row while still reading.** When a value repeats, its own row is one of those read. Ask what could go wrong if it changes halfway. Let them run `wide-zigzag`: 5, not 4.

## Prerequisites

- Subsequences: skipping elements but keeping the order.
- A grid of answers filled from earlier answers.
- The absolute difference of two numbers.
