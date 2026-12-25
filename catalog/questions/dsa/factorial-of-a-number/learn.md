## Pattern

Build a product one number at a time. Recursion does it with calls that wait for a smaller answer. A loop does it with one value that takes in the next number.

## Key insight

The answer for a number is that number times the answer for one less. Start from the smallest answer, 1, and go up: then each multiplication has what it needs, and nothing has to wait.

## Questions that lead there

1. Show `question`. What are the answers for 1, 2, 3 and 4? What turns each one into the next?
2. If you already had the answer for 4, how would you get the answer for 5?
3. Could a function call itself to get that smaller answer? Where must it stop, and what should it return there?
4. Show `calls`, then step through it. Why can't the top call multiply first? What does each blue call wait for?
5. How many calls are open at the deepest point?
6. What if you start at 1 and go up? How many products do you have to keep?
7. Show `loop`, then step through it. After each step, which n is the newest product the answer for?
8. What does the loop do when n is 0, and what does it return?
9. How large is the answer for 13? Show `too-small`, then step through it. Why is only the last bar a problem?

## Traps

- **Stopping the calls at 1.** Ask: "Which call comes after the call for 0?" Let them run `zero-factorial`.
- **Starting the product at 0.** Ask: "What is 0 times any number?" Let them run `one`.
- **Stopping one number early.** Ask: "Does your loop multiply by n itself?" Let them run `example-1`, where leaving out 3 gives 2.
- **A 32-bit integer.** Ask: "How large is the answer for 13, and what does your type hold?" Let them run `thirteen-overflows-int32`.

## Prerequisites

- A loop over a range of whole numbers, including a range that is empty.
- A function that calls itself, with a base case where it stops.
- What happens when a number is too large for its type.
