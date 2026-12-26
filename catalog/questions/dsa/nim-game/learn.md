## Pattern

A two-player game where each move leaves a smaller pile. Decide who wins from the small piles up, then look for a rule and say why it holds. Here the rule is a remainder.

## Key insight

Whatever one player takes, the other can bring the round to four stones. So a multiple of four is a loss for the player about to move. From any other pile, take the 1, 2 or 3 extra stones and hand over a multiple of four.

## Questions that lead there

1. Show `question`. What may you take from 5 stones, and what does each choice leave?
2. If you face 0 stones on your turn, who took the last one? So who won?
3. Who wins with 1, 2 or 3 stones? And with 4, where you can't take them all?
4. If you know the winner for every smaller pile, how do you decide the next one? Show `smaller-first`, then step through it.
5. Is one good move enough to call a pile a win? What must you check before you call it a loss? Stop at 4, then at 8.
6. Could we fill two billion boxes? Look at the red ones. What do they have in common?
7. Is that luck, or will it hold for ever? Show `rounds-of-four` with only the stones. If you take 1, what can your friend take to finish the row? If you take 2, or 3?
8. Step through the rest. Who takes the last stone?
9. With 10 stones, how do you make your friend face full rows? Show `extra-first`, then step through it.
10. So what is the one check on the size of the pile?

## Traps

- **Only odd piles win.** Ask what you can leave from 6 stones. Let them run `six-stones-trap`.
- **Multiples of three lose.** A turn takes up to three, so three looks special. Ask what you can take from a pile of 3. Let them run `three-stones-trap`.
- **Only a pile of 4 loses.** Ask what your friend does after each move from 8. Let them run `only-four-trap`.
- **Mixing up whose win it is.** A box is about the player who faces that pile. A good move leaves a pile that loses. Let them run `example-2`.

## Prerequisites

- The remainder after dividing by a number.
- Filling a list from its smallest case up.
