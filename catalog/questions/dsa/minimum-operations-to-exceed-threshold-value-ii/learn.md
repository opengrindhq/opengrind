## Pattern

Repeatedly take the smallest items out of a changing collection, combine them, and put the result back. Keep a structure that always gives the smallest item quickly.

## Key insight

Each step only needs the two smallest numbers. A new number can land anywhere in the order, so sorting the list again each time wastes effort. A structure built for "remove the smallest, add anything" does each step in logarithmic time.

## Questions that lead there

1. Which two numbers does every operation use?
2. After an operation, where does the new number belong in the order?
3. How many operations can there be, and what does sorting cost each time?
4. Is there a structure that gives back the smallest item after you add new items?
5. What is the cost of one pop and one push in that structure?

## Traps

- **Taking the new number last.** Ask: "Could the new number be smaller than something waiting in the line?" Let them run `queue-trap`.
- **Counting a number that equals the threshold.** Ask: "Does a number equal to k already reach k?" Let them run `exact-threshold-trap`.
- **Overflow.** Ask how large `2 * x + y` can get, and what a 32-bit integer does with it. Let them run `overflow-merge`.

## Prerequisites

- Sorting a list.
- A min-heap or priority queue: push, pop and peek.
