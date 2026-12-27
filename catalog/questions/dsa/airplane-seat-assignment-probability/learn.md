## Pattern

A chain of random picks where most picks only pass the choice to someone else. Find the few picks that settle the answer, then compare their chances. This is a symmetry argument.

## Key insight

The random picks stop when someone takes seat 1 or seat `n`. Seat 1 saves the last passenger's seat, and seat `n` loses it. At every pick before the last passenger boards, both seats are free, and they are equally likely. So the answer is one half for any `n` above 1.

## Questions that lead there

1. Show `question`. Which seat does passenger 1 want? Which seats might they get?
2. Make it three passengers. If passenger 1 picks seat 1, what happens to the others? And if they pick seat 3?
3. If they pick seat 2, is anything settled for passenger 3? Show `three-passengers`, then step through it. What do the green boxes add up to?
4. How many ways to board are there with four passengers, or with 40? Could we list them all?
5. Now six passengers. Show `one-boarding`, and stop after passenger 3. Who will be displaced next?
6. Step on. After someone takes seat 1, can anybody else be displaced? Why not?
7. So which two seats can stop the random picks? What does each one mean for the last passenger?
8. Say passenger 4 is displaced. Which seats are taken by then? Count the people on board to check.
9. Show `every-pick`, then step through it. In each row, compare green with red. What do you see?
10. Can the picks go past passenger 5? So what is the chance for six passengers?
11. Small cases all give one half. Is that a proof? Use the count from question 8 to say why it holds for 100.
12. Is there any `n` where seat 1 and seat `n` are the same seat?

## Traps

- **One over the number of seats.** It feels as if the last passenger could end up in any seat. Ask which seats can still be free when they board. Let them run `three-passengers`.
- **One half for every plane.** Ask what a single passenger can do. Let them run `example-1`.

## Prerequisites

- Chance as a fraction, and adding the chances of separate cases.
- Multiplying the chances of two picks made one after the other.
