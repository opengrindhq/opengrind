## Pattern

A running maximum: one pass over the array that keeps the largest value read so far.

## Key insight

An element that isn't larger than the best so far can be forgotten. The best is a real element and is at least as large. So one kept value is enough.

## Questions that lead there

1. Show `question`. How would you find the largest value with no cleverness at all?
2. Suppose we sort a copy. Where is the largest value then? Show `sort-copy`, then step through it.
3. How many of the sorted values do we read? What did the sort do that we didn't need?
4. Go back to the array. After reading only the first element, what is the largest value so far?
5. Read one more element. When does it change your answer, and when can you forget it?
6. Show `rising-line`, then step through it. Before each step, ask whether the line will move.
7. At the second 7, does it matter whether the best is replaced?
8. Can the line ever go down? What does that say about the crossed-out values?
9. When the array is over, why is the best the answer?
10. Could any method skip reading an element and still be sure?

## Traps

- **Starting the best at zero.** Ask what the answer should be when every value is negative. Let them run `start-at-zero-trap`, then show the picture of the line started at zero.
- **Skipping a position.** The first element is already the best, so the loop starts at position 1. Ask which positions the loop reads. Let them run `second-slot-trap`.
- **Returning the position.** The question asks for the value. Let them run `example-1`: the answer is 7, not 2.

## Prerequisites

- Arrays and reading an element by its position.
- A loop with a condition that updates a variable.
