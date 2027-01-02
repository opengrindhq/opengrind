## Pattern

Simulation. The rules leave no choices, so follow them one turn at a time and stop at the first turn that can't be taken.

## Key insight

Every turn takes a fixed number of stones, so each pile has only one possible game. The player whose turn can't be taken loses.

## Questions that lead there

1. Show `question`. How many stones must Alice take first? And Bob after her?
2. Does either player ever get to choose how many to take?
3. So how many different games can be played with one pile?
4. With 30 stones, what is left after Alice's first turn? Is that enough for Bob?
5. What must you remember from one turn to the next?
6. Show `turn-by-turn`, then step through it. Before each step, ask whether the pile covers the next row.
7. Who loses when a row can't be filled? So what do you return?
8. What happens with 5 stones? How many turns are taken?
9. If Alice can take her first turn, has she won? Show `first-turn-only`, then step through it.
10. How many turns can a game with 50 stones have?

## Traps

- **Looking only at the first turn.** Ask what happens after Alice takes 10 of 19 stones. Let them run `nineteen-trap`.
- **A strict comparison.** Ask whether a turn can take every stone that is left. With "more than", Alice can't even start on `exactly-ten`.
- **Naming the wrong winner.** When the loop stops, the player whose turn it is loses. Let them run `example-3`: no turn is taken, and Alice loses.
- **Forgetting to lower the amount.** If every turn takes 10, Alice seems stuck on her second turn with 27 stones. Let them run `twenty-seven-stones`.

## Prerequisites

- A loop that runs while a condition holds.
- A true or false value that flips on every pass.
