## Pattern

A running total: carry one number through the array and add each element to it.

## Key insight

The sum with one more element is the last sum plus that element. So one number is all you need to remember.

## Questions that lead there

1. Show `question`. Add these up out loud, one element at a time. What did you say after each one?
2. When you reached the last element, did you still need the first one? What did you need?
3. So what should the code remember between two elements?
4. What should that number be before any element is added? Why is that the right start?
5. Show `one-total`, then step to the first total. Which two numbers were added to make it?
6. Step to the zero, then to the negative element. Does either need a special case?
7. Step to the end. How do you know that no element was missed or added twice?
8. Show `wrong-skip`, then step through it. Which skipped element did the harm, and why not the other?
9. Could any solution get the sum without reading every element?

## Traps

- **Adding only the positive elements.** Ask: "What should a negative element do to the total?" Let them run `all-negative`.
- **Stopping one element early.** With a single element, the loop never runs and the total stays at 0. Let them run `example-3`.
- **Starting the total at the first element, then looping over all of them.** The first element is added twice. Let them run `single-positive`.
- **Returning from inside the loop.** The code answers after the first element. Let them run `example-1`.

## Prerequisites

- A single loop over an array.
- Adding negative numbers.
