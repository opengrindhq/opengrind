## Pattern

Two pointers from opposite ends of a sorted list, where each sum safely finishes at least one value.

## Key insight

Add the smallest and the largest value still in play. If the sum is too big, the largest is too big with every partner left. If it is too small, the smallest is too small with every partner left. If it matches, both are finished, because no value repeats. Every sum finishes a value.

## Questions that lead there

1. Show `question`. Which pairs work here? Which values are in no pair?
2. How would you find every pair with no cleverness at all? Show `every-pair`, then step through it.
3. Why does the code keep going after a match?
4. How many pairs do 100,000 values make? How many of them does one sum settle?
5. Back to the first example. Add the first and the last value: 13, too big. Can 11 pair with anything else in the list?
6. So what can you do with 11? What would you do if the sum were too small?
7. When the sum matches, could either value be in a second pair? What does that let you do?
8. Show `walk-in`, then step through it. At each step, which pairs does one sum cross out?
9. What should happen when both pointers reach the same node? Show `middle-alone`, then step through it.
10. Where do you need the links back to the previous node?

## Traps

- **Pairing a node with itself.** Ask what they are adding when both pointers stand on one node. Let them run `middle-self-trap`.
- **Moving the wrong pointer.** Ask which way the sum has to change, and which pointer changes it that way. Let them run `small-sum` and `powers-of-ten`.
- **Stopping at the first match.** Ask whether there could be a second pair. Let them run `one-to-ten`.
- **Reading an end that isn't there.** Ask what the first and last values of an empty list are. Let them run `empty-list`.

## Prerequisites

- Sorted lists, and what a larger or smaller value does to a sum.
- A doubly linked list: each node links to the next one and the one before.
