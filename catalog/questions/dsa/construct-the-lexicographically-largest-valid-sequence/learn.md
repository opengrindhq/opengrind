## Pattern

Fill the answer one position at a time, trying the best choice first, and undo a choice when it leads nowhere.

## Key insight

Trying the largest number first makes the first complete answer the largest one, so the search can stop there. A choice that fits now can still strand a later spot, so the search has to be able to go back and try again.

## Questions that lead there

1. Where does the largest number, n, have to go? How much room does it need?
2. Fill the first empty spot. Which numbers fit, and what does each one force later?
3. Could a choice that fits now leave a spot that nothing can fill?
4. When you get stuck, which earlier choice should you change?
5. Why does trying the largest number first give the largest sequence, not just any sequence?

## Traps

- **Taking the first number that fits.** Ask whether the spot left after that choice can always be filled. Let them run `six-stuck`.
- **Never going back.** Ask what happens to the sequence when a spot stays empty. Let them run `six-stuck`.
- **Trying the smallest number first.** Ask which sequence that finds first, and whether it is the largest. Let them run `eight`.

## Prerequisites

- Recursion, and how to undo a change on the way back.
- Placing items by position and checking that a second spot is free.
- Comparing sequences from the front, position by position.
