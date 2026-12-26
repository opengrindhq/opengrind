## Pattern

Binary search on the answer. There is no list to search, only the peaks that could be the answer, and a test for each: does the cheapest row with this peak fit in max_sum?

## Key insight

For a fixed peak, the cheapest row falls by 1 at each step away from it and then stays at 1. A higher peak always makes that row cost more, so one try settles many peaks.

## Questions that lead there

1. Show `question`. If the marked place holds 3, what is the least its neighbours can hold?
2. Suppose the peak is fixed. What should every other value be, to keep the total small? Show `cheapest-row`, one part at a time.
3. What happens to the slope when it reaches 1 before the end of the row?
4. How would you add up 4, 3 and 2 without adding them one by one? Show `one-slope`, one part at a time.
5. So how do you get the cost of one side when the slope reaches the end? And when it reaches 1 early?
6. What is the simplest way to find the best peak now? Show `raise-peak`, then step through it.
7. How many tries is that when n is 1 and max_sum is a billion?
8. If a peak of 9 costs too much, what do you know about 10? If 4 fits, can the answer be 3?
9. So which peak should we try first? Show `halve-peaks`, then step through it. After each step, ask which peaks are left.

## Traps

- **Forgetting the ones.** Ask: "The slope is down to 1 and places are left. What do they hold?" Let them run `trap-flat-tail`.
- **Letting values reach 0.** Ask for the smallest total that five places can have. Let them run `trap-positive-integers`.
- **A strict comparison.** Ask: "The cheapest row uses the whole total. Is that allowed?" Let them run `example-1`.
- **Returning the wrong end.** When the search ends, the low end is one past the best peak. Let them run `example-4`.
- **Overflow in the slope sum.** Ask how large the product gets when half a billion places are on one side. Let them run `wide-limits` with 32-bit integers.

## Prerequisites

- Binary search in a sorted list.
- The sum of numbers that fall by 1 each time.
- The largest value a 32-bit integer can hold.
