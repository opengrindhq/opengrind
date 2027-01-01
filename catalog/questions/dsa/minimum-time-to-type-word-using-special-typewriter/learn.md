## Pattern

Greedy: one letter at a time, take the cheaper of two moves that end in the same place.

## Key insight

The two ways to a letter add up to the whole circle of 26 steps. Both end on the same letter, so the shorter one is always safe.

## Questions that lead there

1. Show `question`. The word is "ca". What does the pointer do in the first three seconds?
2. Typing costs one second for every letter. So what part of the time can we save?
3. The pointer is on one letter and the next is somewhere else on the circle. How many ways are there to get there?
4. How would you find the shorter one with no cleverness at all? Show `count-both`, then step through it.
5. Look at the two counts under each letter. What do they add up to when the pointer moves? Why?
6. So if you know one count, how do you get the other?
7. Number the letters from 0 to 25. How do you get one of the two counts without walking? Show `one-subtraction`, then step through it.
8. Could the longer way ever pay off for a later letter? Where does the pointer end up after each way?
9. What has to change after a letter is typed, before you look at the next one?

## Traps

- **Measuring only along the alphabet.** Ask how far z is from a on the circle. Let them run `wrap-trap`, and show the picture where only the straight way is measured.
- **Forgetting the second for typing.** Ask what "aaa" costs when the pointer never moves. Let them run `example-3`.
- **Never moving the start.** Measuring every letter from a ignores where the pointer is now. Let them run `example-1`.
- **Leaving out the absolute value.** Going from c back to a gives a negative gap. Let them run `example-1`.

## Prerequisites

- Turning a letter into its place in the alphabet.
- Absolute value, and the smaller of two numbers.
- A loop that remembers one value from the step before.
