## Pattern

Keep one running value per key in a hash map, and work out a ranking from those values only when it is asked for.

## Key insight

A player's points are one total, however many calls added to it. `top` only needs the K highest totals. Sorting the totals once puts those K side by side, so nothing has to be searched for again.

## Questions that lead there

1. Show `question`. Player 7 scores twice. How many points does that player have when the first `top` is called?
2. So what should the board remember: each call, or something for each player?
3. What does `addScore` change? What does it do for a player who is new?
4. Now `top(3)` with five players. With no cleverness, how would you find the highest total? And the next one? Show `pick-again`, then step through it.
5. In that picture, how many times is each total read? What if there are 500 players and K is 500?
6. Two players there have the same total. Do both count?
7. How could the totals be arranged so the next highest needs no search? How often would you arrange them?
8. Show `sort-once`, then step through it. What does `reset(3)` change, and why does the next `top(2)` give 60?
9. Take any total after the first K. Could swapping it in raise the sum?
10. Someone stores every `addScore` as its own entry. Show `split-score-trap`, then step through it. Why does `top(1)` return 10 and not 30?

## Traps

- **Keeping each add as its own entry.** Ask how many places one player can take in the top. Let them run `trap-repeat-adds`.
- **Replacing the total instead of adding to it.** Ask what a second add does to the points already there. Let them run `trap-later-score-counts`.
- **Adding the lowest totals.** Many sorts go from lowest to highest unless told otherwise. Let them run `trap-takes-best-players`.
- **Marking picked totals in the stored ones.** Picking one at a time must mark a copy, or the next call sees the marks as scores. Let them run `all-equal-scores`.
- **Marking every total equal to the one picked.** Tied players both count. Let them run `example-3`.

## Prerequisites

- Hash maps: reading and changing the value for a key, with zero for a key that isn't there.
- Sorting a list from highest to lowest and adding up its first few items.
