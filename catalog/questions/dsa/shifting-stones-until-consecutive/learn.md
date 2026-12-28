## Pattern

Sort the stones. Count free spots for the most moves, and carry a window as wide as the number of stones along the line for the fewest.

## Key insight

The two answers need two ideas. For the most, the first lift gives up the gap at one end, and after it each move uses up just one free spot. For the fewest, the finished stones fill as many spots in a row as there are stones, so choose the stretch that already holds the most of them.

## Questions that lead there

1. Show `question`. Which stones may you lift now, and where may the stone at 15 land?
2. After a move, can a stone ever land outside the stones that are left?
3. You want the game to last. Where do you put the stone you lift, and why there?
4. Show `slow-game`, then step through the game from the left. How many free spots does each move use up?
5. Now step to the game from the right. Why is it so short?
6. So how can you count the moves of the longest game without playing it?
7. Now for the fewest. What does the line look like when the game is over?
8. If you knew which five spots the stones end on, which stones could stay?
9. Show `every-stretch`, then step through it. What do the green spots and the orange stones have in common?
10. Why is it enough to start a stretch at a stone?
11. When the stretch starts one stone later, which stones do you have to look at again? Show `slide`, then step through it.
12. Take stones at 1, 2, 3, 4 and 10. Can one move finish the game? Show `lone-stray`, then step through it.
13. When does an empty spot at the end of the stretch cause no trouble?

## Traps

- **Counting one move for a lone far stone.** Ask: "Would the stone still be an edge stone where it lands?" Let them run `trap-block`, then show the picture of it.
- **Charging two moves whenever one stone is outside.** Ask: "What if the empty spot is between the other stones?" Let them run `five-with-hole`.
- **Counting every free spot for the most moves.** Ask: "What happens to the gap beside the first stone you lift?" Let them run `shuffled-three`.
- **Lifting first from one end only.** Ask: "Which end's gap would you rather give up?" Let them run `span-limits` and `seven-steps`.
- **Forgetting to sort.** Ask: "Which two stones are the edge stones in this list?" Let them run `six-shuffled`.
- **A stretch one spot too wide.** Ask: "How many spots do the stones fill at the end?" Let them run `seven-steps`.

## Prerequisites

- Sorting a list and reading the gaps between neighbours.
- A pass over a list with two positions that both move forward.
