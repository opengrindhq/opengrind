## Pattern

Recursion on a stack: hold the top value, sort the rest, then insert the held value where it belongs. This is insertion sort with calls in place of loops.

## Key insight

In a sorted stack the smallest value is on top. So the values smaller than the held one are all at the top, together. Lift them off, push the held value, and put them back.

## Questions that lead there

1. Show `question`. Which value can we reach first? Can we tell where it belongs yet?
2. Say we take that value off and hold it. What is left to do, and how is it like the problem we started with?
3. When does taking values off end? Show `take-apart`, then step through it.
4. We have no second stack. Where are the values kept while we wait?
5. Say the rest is sorted and we still hold 7. Show `where-it-goes` with only the sorted rest. Where are the values smaller than 7?
6. How do we get 7 under them? Show the rest of `where-it-goes`.
7. We can only touch the top. If the top is smaller than the held value, what is left to do after lifting it off?
8. When does the insert stop? Show `put-back`, then step through it.
9. What if the insert swapped once with the top and stopped? Show `one-swap`, then step through it.
10. What should happen when the top is equal to the held value?
11. How many values can one insert lift off? What does that make the total for 100 values?

## Traps

- **Comparing the wrong way round.** Ask which value should be at the bottom at the end. Let them run `two-items`.
- **Swapping once and stopping.** Ask what happens when two values are smaller than the held one. Let them run `deep-insert-trap`.
- **Forgetting to put the lifted values back.** Ask where a lifted value goes after the insert. Let them run `two-items`.
- **Inserting without sorting the rest first.** Ask what must be true of the stack before an insert. Let them run `deep-insert-trap`.

## Prerequisites

- Recursion with a base case.
- Push, pop and top on a stack.
