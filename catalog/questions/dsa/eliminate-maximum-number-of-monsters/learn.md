## Pattern

Greedy by deadline: each item has a deadline, each time slot handles one item, and the earliest deadline goes first.

## Key insight

A monster that arrives later can wait for any shot that one arriving sooner could. So shoot the soonest arrival first. Shot number k, counting from 0, is fired at minute k, and the first one that comes too late ends the game.

## Questions that lead there

1. Show `question`. What do the distance and the speed tell you together?
2. A monster is 9 km away and walks 4 km a minute. Which shots could still hit it? And one that arrives at exactly minute 4? Show `arrivals`, then step through it.
3. It is minute 0 and you have one shot. Which monster can't wait? Show `nearest`, then step through it.
4. How many monsters does each shot look through? How much work is that for 100,000 monsters?
5. A plan shoots the later arrival first. What happens if the two monsters trade shots? Show `swap`, both parts.
6. So do you need to search again every minute, or could you settle the order once?
7. With the arrivals in order, which minute does each monster's shot come at? Show `walk`, then step through it.
8. At the red cell, how many monsters are in by that minute, and how many shots came before it? Could another order do better?

## Traps

- **Rounding the arrival down.** Ask: "If a monster gets in after half a minute, can the shot at minute 0 hit it?" Let them run `half-minute`.
- **Shooting in list order.** Ask what happens when a monster later in the list arrives sooner. Let them run `listed-late`.
- **Counting a tie as a hit.** Ask who wins when a monster gets in at the same instant as the shot. Let them run `example-2`.

## Prerequisites

- Sorting a list of numbers.
- Whole-number division and its remainder.
- Saying why a greedy choice is safe, at least informally.
