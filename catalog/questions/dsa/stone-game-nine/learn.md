## Pattern

Counting by remainder modulo 3, in a game where every move after the first is forced.

## Key insight

Once a stone is taken, the total is one over or two over a multiple of 3. Only stones that are just as far over are safe, along with multiples of 3, which only pass the turn. So the opening decides the game, and three counts tell us how it ends.

## Questions that lead there

1. Show `question`. Alice takes the 4. What must Bob do, and what happens?
2. Swap the 4 for a 1 or a 7. Does the game change? What about a stone matters?
3. The total is one over a multiple of 3. Which stones are safe to take, and which lose?
4. What does a multiple of 3 do to the total? Why can't Alice open with one?
5. Show `play-out` at its start, then step through it. At each step, ask what the next player can safely take.
6. How many real choices did Alice have? How many did Bob have?
7. Leave out the spares. After Alice opens, which group does Bob take from, and which does Alice take from?
8. So which group should Alice open from, and when can't she win? Show `count-groups`, then step through it.
9. Now there is one spare. Who wants to run out first? Show `one-spare`, then step through it.
10. How much larger must the larger group be? Show `gap-of-two`, then step through it.

## Traps

- **Checking only that both groups have a stone.** Ask what an odd number of spares does to the turn. Let them run `nine-and-fours`.
- **Accepting a gap of exactly two.** Ask how many stones are left when the safe ones run out. Let them run `odd-zeros-gap-two`.
- **Using the gap rule for every row.** Ask what two spares do to the turn. Let them run `spread-six`.
- **Playing the game out, but calling it a win whenever Bob is next.** An empty row is a win for Bob. Let them run `odd-zeros-gap-two`.

## Prerequisites

- The remainder after dividing by 3, and how it changes when you add.
- Counting items into groups in one pass.
