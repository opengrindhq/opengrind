## Pattern

Two pointers from opposite ends, splitting a list into two groups in place.

## Key insight

The front is for evens and the back is for odds. A number that is already on its side can stay. When both ends hold a number that belongs on the other side, one swap settles both.

## Questions that lead there

1. Show `question`. What must be true of the answer? Does the order inside the evens matter?
2. Would sorting by size work? Try nine, eight, one, two.
3. What is the only thing about a number that counts here? How could a sort look at just that? Show `by-parity`, then step through it.
4. How many different keys are there? Is a full sort needed for that?
5. We don't know where the odds should start. Which places of the answer are we sure about?
6. The first number is even. Does it ever have to move? What about a last number that is odd?
7. The first number is odd and the last is even. What one move helps both?
8. The first and the last are both odd. Which one is settled, and which one waits?
9. Show `both-ends`, then step through it. What is true of every green number, and of every orange one?
10. The pointers meet on one number that was never checked. Why is that fine?

## Traps

- **Sorting by size.** Ask: "Does the one have to come after the two?" Let them run `sorted-trap`.
- **Filling both groups from the first place.** Ask: "Two evens are already written. Where does the first odd number go?" Let them run `offset-trap`.
- **Moving both pointers on every step.** Ask: "Both ends are odd. Is the left one settled?" Let them run `repeat-mix`.
- **Swapping after the pointers have crossed.** Ask: "Each pointer skips ahead in its own loop. Are they still the right way round when you swap?" Let them run `falling`.

## Prerequisites

- Reading and writing a list by index.
- The remainder operator, for telling even from odd.
- Swapping two items of a list.
