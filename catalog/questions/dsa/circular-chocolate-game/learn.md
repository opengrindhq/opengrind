## Pattern

Simulation replaced by counting: find when the game ends, then count the turns before it.

## Key insight

Each lap takes one chocolate from every stack. So the game ends at the first stack with the fewest chocolates, after `fewest × N + first` turns.

## Questions that lead there

1. Show `question`. Who takes the first chocolate, and who loses in this game?
2. How would you find the winner by following the rules? Show `every-turn`, then step through it.
3. After a number of turns, how do you know who moves next?
4. How many turns can a game last, with 100,000 stacks of 10,000 chocolates?
5. In one whole lap, how many chocolates does each stack lose?
6. So in which lap is a stack of 2 chocolates found empty? Laps count from 0.
7. Which stack is found empty first? What if two stacks tie? Show `earliest-empty`, then step through it.
8. How many turns are played before the pointer gets there? Show `count-turns`, then step through it.
9. What does an odd count say about who faces the empty stack?

## Traps

- **Forgetting the whole laps.** The position alone isn't the turn count. Let them run `single-stack-one`.
- **Keeping the last of tied stacks.** Ask which of the two the pointer meets first. Let them run `two-laps-tie`.
- **Naming the loser.** An odd count means Bob faces the empty stack, so Alice wins. Let them run `example-1`.
- **Playing every turn.** It is correct, but takes a billion turns on `full-stacks`.

## Prerequisites

- One pass over a list that remembers the smallest value and its position.
- Telling odd from even with the remainder after dividing by 2.
