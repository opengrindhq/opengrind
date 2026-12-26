## Pattern

Things go in steps, and each one waits for what stands in front of it. Work out when each one goes in a single pass, with a monotonic stack, and don't replay the steps.

## Key insight

An element goes one step after the slowest element between it and the nearest bigger one on its left. With nothing in between, it goes in step 1. With nothing bigger on its left, it never goes.

## Questions that lead there

1. Show `question`. Which elements go in the first step, and why those?
2. What is the simplest way to count the steps? Show `every-step`, then step through it.
3. In that picture, why does the 6 stay in the first three steps? What changes in the fourth?
4. Take two huge values, then 1, 2, 3 and so on. How many elements go in each step? What does that cost for 100,000 elements?
5. Pick one element and its nearest bigger one on the left. Can anything between them remove it?
6. So what is it waiting for? If several elements are in between, which one decides? Show `waiting`, then step through it.
7. What if nothing on the left is bigger?
8. A new element arrives. Which earlier elements must it wait for, and which one stops the search?
9. Once a new element has outlasted an earlier one, can a later element still need the earlier one? Show `stack-walk`, then step through it.
10. There is a loop inside a loop. How many times can one element go on the stack, and come off? So is the pass quadratic?
11. What if the element on top is equal to the new one? Show `equal-stays`. And what if you wait only for the last one off? Show `last-one-off`, and ask what the red cell means.

## Traps

- **Leaving equal elements on the stack.** Ask: "Can a 5 remove the 5 after it?" Let them run `equal-pair`.
- **Waiting for the last one off the stack.** Ask: "Three elements are in your way. Which one decides when you go?" Let them run `ladder-with-ties`.
- **Returning the last element's step.** Ask which element goes last of all. Let them run `mixed-small`.

## Prerequisites

- Walking an array from left to right.
- Using a stack: push, pop and look at the top.
