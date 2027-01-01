## Pattern

Find the values that can never qualify, keep them in a hash set, then take the smallest value left.

## Key insight

A number is stuck only when one card has it on both sides. Any other number can be laid face down on every card that has it.

## Questions that lead there

1. Show `question`. How many numbers have to be good at the same time?
2. Pick one number. How would you lay the cards to give it the best chance?
3. How can you tell from what faces up whether it worked? Show `try-each`, then step through it.
4. Which numbers still faced up? What did the card showing them look like?
5. Can a card with two different numbers ever force one of them up?
6. So how could you find every stuck number before trying any? Show `collect`, then step through it.
7. At card 2, why does the 4 on card 1 turn red too?
8. What is left to do with the other numbers? Show `smallest`, then step through it.
9. What if every number is stuck?

## Traps

- **Dropping every number that is on a front.** Ask: "Can that card be flipped?" Let them run `front-back-swap`.
- **Looking for the answer only on the backs.** Ask what a flip does to a front number. Let them run `min-on-front`.
- **Calling a number stuck when it is on one card's front and a different card's back.** Ask whether any single card forces it up. Let them run `example-3`.
- **Returning the starting value when nothing is good.** Let them run `all-matched`.

## Prerequisites

- Arrays and a single pass over them.
- A hash set: adding a value, and asking whether a value is in it.
