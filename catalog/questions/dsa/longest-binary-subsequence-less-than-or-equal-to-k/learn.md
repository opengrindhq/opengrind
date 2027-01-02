## Pattern

Greedy from the right end, where the cost of keeping a character is known at the moment you decide.

## Key insight

A one is worth two to the power of the number of characters kept after it. Going from right to left, that number is already settled. So keep every zero, and keep a one while it still fits.

## Questions that lead there

1. Show `question`. What does a zero cost at the very front of the kept string? What does it cost behind a one?
2. How many subsequences does a string of 1,000 characters have?
3. Two choices keep the same number of characters. We put the same character in front of both. Which one is still smaller?
4. So what is worth remembering for each length? Show `lengths`, then step through it.
5. Could we decide each character just once? Try it from the left. Show `front`, then step through it.
6. What made the first one so expensive there?
7. From which end do we already know how many characters follow a one?
8. In that order, what do we do with a zero? And with a one? Show `walk`, then step through it.
9. A zero does double the ones in front of it. Why is keeping it still right? Lead them to swap the first kept one for the zero.
10. A one doesn't fit. Can anything further left still be kept?

## Traps

- **Deciding from the left.** Early ones are kept and then doubled by all that follows. Let them run `one-then-zeros`.
- **Counting only the ones after a one.** Ask what the string one, zero is worth. Let them run `zero-after-one`.
- **Stopping at the first one that doesn't fit.** Zeros further left are still free. Let them run `example-3`.
- **Filling all the lengths upward in place.** One character gets used more than once. Let them run `example-2`.
- **Needing the value to stay under k.** A value equal to k is allowed. Let them run `single-one`.

## Prerequisites

- Reading a binary number: each place is worth twice the one to its right.
- What a subsequence is.
- Keeping one best value for each size, for the first approach.
