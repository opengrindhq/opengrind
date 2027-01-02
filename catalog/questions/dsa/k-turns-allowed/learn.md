## Pattern

Count the paths into each cell, split by everything the next move depends on: the way the path came in and its turns so far. This is dynamic programming on a grid.

## Key insight

Paths that share a cell, a way in and a number of turns all gain the same from the same next move. So one count can stand for all of them. Going straight on keeps the number of turns, and turning adds one.

## Questions that lead there

1. Show `question`. Where does each path turn, and why does only one of them count?
2. How would you find the answer with no cleverness at all? Show `every-path`. Which totals are within the limit?
3. How many paths does a 50 by 50 grid have? So what would we like to do with paths that share a cell?
4. Show `same-cell`. Both paths have one turn. Will the same next move cost them the same? Then show the next stage.
5. So what must a cell remember about its paths?
6. Show `one-move`. Which paths keep their number of turns when they move right? Which gain one? Step through it.
7. Why is it safe to drop the crossed-out path for good?
8. Show `tables` at its start. Why are the two first moves written in before the loop?
9. Step through `tables`. Which table does a blue cell feed? Which one does an orange cell feed?
10. At the last cell, which counts make up the answer?
11. What if the last sum stops one slot early? Show `strict-limit`, then step through it.

## Traps

- **Leaving out paths with exactly k turns.** Ask: "If a path makes exactly k turns, is it allowed?" Let them run `strict-limit-trap`.
- **Counting the first move as a turn.** Ask what direction a path has before it moves. Let them run `five-square-k1`.
- **Adding a turn on every move.** Ask how many turns a path along one row makes. Let them run `single-row`.
- **Forgetting the grid of one cell.** Its only path makes no move, so neither table holds it. Let them run `one-cell`.
- **Taking the remainder only at the end.** The true count doesn't fit in 64 bits. Let them run `large-max` in C++, Java or JavaScript.

## Prerequisites

- Walking a grid row by row.
- Counting the right-and-down paths of a grid with no limit.
- Why a large count is kept modulo a number.
