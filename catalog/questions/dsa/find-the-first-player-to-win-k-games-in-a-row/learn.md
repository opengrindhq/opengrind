## Pattern

Play the process out, and stop as soon as the rest of it is certain.

## Key insight

The strongest player takes the front within the first `n - 1` games and never loses it. So the answer is whoever reaches `k` before that, or else the strongest player.

## Questions that lead there

1. Show `question`. Who plays first, and where does each of them stand afterwards?
2. How would you play this out in code? What do you need to keep? Show `every-game`, then step through it.
3. When a new player takes the front, how many wins in a row do they have?
4. What happens to this loop when `k` is a billion?
5. Look at the games after player 4 takes the front. Could any of them end differently? Why not?
6. So when can we stop? Show `settled`, then step through it.
7. Could someone else win before the strongest player arrives? Show `early-winner`, then step through it.
8. A loser goes to the back. Who is in front of them there? So how many games can pass before the strongest player plays?

## Traps

- **Returning the strongest player at once.** Ask whether the strongest player always gets to play. Let them run `early-streak-trap`.
- **Starting a new front player at zero.** Ask how they got to the front. Let them run `scattered`.
- **Putting the loser back at the front of the line.** Ask who the next opponent should be. Let them run `example-2`.
- **Playing every game that is asked for.** Ask how long a billion games would take. Let them run `min-pair-huge-k`.

## Prerequisites

- A queue: adding at the back and taking from the front.
- Finding the position of the largest value in one pass.
