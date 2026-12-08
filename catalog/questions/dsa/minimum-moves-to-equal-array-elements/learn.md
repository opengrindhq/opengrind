## Pattern

A count of moves that looks like it needs a simulation, but reduces to one pass over the array with a single formula.

## Key insight

A move that leaves one element out is the same as moving that element one step down relative to all the others. So every element must fall to the smallest value, and the moves add up to the total distance above that smallest value.

## Questions that lead there

1. What does one move do to the gap between the left-out element and each of the others?
2. Could the answer ever go down if you left out the smallest element?
3. Which element never has to move?
4. How far does every other element have to fall to meet it?
5. What is the total of those distances, written with the sum and the smallest value?

## Traps

- **Aiming for the largest value.** Ask which way the left-out element moves relative to the rest. Let them run `raise-to-max-trap`.
- **Off-by-one in the count.** Ask how many elements are measured against the smallest one. Let them run `one-less-min-trap`.
- **Forgetting that one element is already the smallest.** Ask what the answer is for a single element. Let them run `single-value`.

## Prerequisites

- Sums and minimums over an array.
- Reasoning about what one move changes relative to the other elements.
