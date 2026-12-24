## Pattern

A greedy choice of piece size: show which sizes are worth keeping, then use the best one until it stops helping. The step before it is dynamic programming over smaller sizes.

## Key insight

Any piece of 5 or more gives a bigger product once a 3 is cut off it. A 4 is the same as two 2s, and three 2s lose to two 3s. So cut off 3s until 4 or less is left.

## Questions that lead there

1. Show `question`. What are two different ways to cut this number, and what does each multiply to?
2. How would you be sure to find the best cut with no cleverness at all?
3. After a first piece, what may happen to the rest? Why is the whole number itself different? Show `tries`, then step through it.
4. What do the two orange boxes ask? What does what a rest gives depend on?
5. In which order could you work out each size once? Show `sizes`, then step through it.
6. For which sizes does keeping them whole win, or at least tie?
7. So which piece sizes could a best answer ever need? What is wrong with a 1?
8. Take the same 6 units as 2s, then as 3s. Which multiplies to more? Show `twos`, then step through it.
9. What does cutting a 3 off a piece of 10 do to the product? Off a piece of 5? Off a piece of 4?
10. So when do you stop? Show `threes`, then step through it.
11. Which two values of `n` does this rule get wrong, and why?

## Traps

- **Two halves.** Ask whether cutting one of the halves again could help. Let them run `eleven-breaks-halves`.
- **Cutting off 2s.** Ask what three 2s make against two 3s. Let them run `nine-breaks-all-twos`.
- **Forgetting that one cut is forced.** Ask what the smallest numbers can be cut into. Let them run `three-is-smallest-split`.
- **Cutting a 3 off a 4.** Ask what is left, and what that does to the product. Let them run `example-4`.
- **Never keeping the rest whole.** Ask what a rest of 2 is worth whole, and what it is worth cut. Let them run `example-4`.

## Prerequisites

- Loops, and a list that stores earlier answers.
- Recursion, for the first approach.
- Comparing two products with a little algebra.
