## Pattern

A greedy pass from left to right: end each element on the lowest value it can have, and remember that value for the next one.

## Key insight

An operation only adds, and each element has to beat the one before it. So each element has a lowest value it can end on, set by its own value and by where its neighbour ended. Ending there takes the fewest operations now, and it leaves the next element the least to beat.

## Questions that lead there

1. Show `question`. Which elements break the rule, and why is the last one among them?
2. Can an element ever go down? So what is the lowest value element 0 can end on?
3. Element 1 is 2, and it has to beat 4. What is the lowest value it can end on, and how many operations is that?
4. Do you have to add 1 at a time to count them?
5. Show `walk`, then step through it. After each step, what does the next element have to beat?
6. Element 2 stays where it is. How did the code know?
7. Would it ever help to raise an element higher than it must go? Show `one-higher`, then step through it.
8. Why can't any plan end an element lower than this one does?
9. What is the only value the code has to remember from one element to the next?

## Traps

- **Comparing with the value the neighbour was given.** Ask what the next element has to beat after a raise. Show the picture given-value, then let them run `trap-flat-run`.
- **Leaving equal neighbours alone.** Ask whether 5, 5 is strictly increasing. Let them run `trap-equal-pair`.
- **Adding the new value to the total.** Ask how many operations take 10,000 to 10,001. Let them run `ceiling-pair`.
- **Sorting first.** Ask whether an operation can move an element. Let them run `example-2`, where sorting gives 1 and the answer is 4.

## Prerequisites

- A loop that carries one value from each step to the next.
- The difference between strictly increasing and never falling.
