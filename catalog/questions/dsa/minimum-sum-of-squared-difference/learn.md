## Pattern

Spend a budget on the largest items, one unit at a time. The result is one level that every larger item is cut down to, and binary search on the answer finds it.

## Key insight

A step saves the most on the largest gap. So the steps cut the tall gaps down to one shared level. A higher level never costs more steps, so checking one level settles a whole side.

## Questions that lead there

1. Show `question`. One pair is 8 and 2. In how many ways can a single step close that gap?
2. So does it matter which list a step comes from? How many steps do we have in all?
3. What does the total lose when a gap goes from 4 to 3? And from 6 to 5?
4. Which gap should the first step go to? Show `one-by-one`, then step through it.
5. Why can no other choice of boxes save more?
6. How many heap steps is that when each budget is a billion?
7. Look at the last step. Which columns are fully gone, and which one is only partly gone?
8. So what single number tells you nearly everything about the final gaps?
9. How many steps does it cost to cut every gap down to 3? What happens to that cost when the level goes up?
10. You can't pay for level 3. Which other levels are settled? What if you can pay for level 5? Show `halve-levels`, then step through it.
11. The level is 4 and one step is left over. What should it do? Show `add-up`, then step through it.
12. Could there be more steps left over than gaps at the level? Why not?

## Traps

- **Forgetting the steps left over.** Ask: "How many steps have you spent, and how many did you have?" Let them run `steps-left-over-at-level`.
- **Thinking a list's steps help only where its number is larger.** Ask what raising the smaller number does to the gap. Let them run `steps-only-on-second-list`.
- **Skipping the check for steps to spare.** With more steps than boxes, the steps left over outnumber the gaps at level 1, and the total goes negative. Let them run `big-budget-matching-lists`.
- **Adding squares in 32 bits.** Ask how large one squared gap can get. Let them run `largest-single-gap` in Java or C++.

## Prerequisites

- Binary search for the first value that passes a check.
- A max-heap, for the slow version.
- Why the squares 1, 4, 9 and 16 grow by 3, 5 and 7.
