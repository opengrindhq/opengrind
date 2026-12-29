## Pattern

Maximum bipartite matching on a grid: colour it like a chessboard, pair dark cells with light ones by augmenting paths, and read the fewest removals off the number of pairs.

## Key insight

Touching pairs that share no cell each need a removal of their own. So the largest set of such pairs is the least you could need, and on a two-coloured grid it is also enough.

## Questions that lead there

1. Show `question`. When two ones touch, what has to happen?
2. What would a single scan do? Show `keep-first`, then step through it.
3. Keeping cell 7 cost two cells. Could the scan have known that when it stood there?
4. Show `chessboard` up to the touching pairs. Can one removal settle several links?
5. Now find links that share no cell. How many removals do two of those need, at least?
6. Show the colours. Why can a link never join two cells of the same colour?
7. So how would you lay as many dominoes as possible? What does a dark cell do when the light cell it wants is covered?
8. Is that the same question you asked for the first dark cell? What does that suggest for the code?
9. Show `lay-dominoes` and step through it. When a domino swings aside, how many are lost and how many are won?
10. The last dark cell gets nothing. Which cells did its search reach?
11. We know two removals are needed. Which two cells would do it? Show `which-go`.
12. Why does every link lose a cell under that rule?

## Traps

- **Keeping the first cell the scan meets.** Ask: "How many neighbours does that corner cost you?" Let them run `l-shape-trap`.
- **Counting every touching pair.** Ask: "Can one removal settle two pairs?" Let them run `plus-shape`.
- **Removing the colour with fewer cells.** It always works, but it can remove too many. Ask: "Does every cell of that colour need to go?" Let them run `example-4`.
- **Never moving a domino.** Ask: "Cell 4 took cell 7. Was that its only choice?" Let them run `example-4`.
- **Keeping one record of asked cells for all the turns.** Ask: "Who marked cell 7, and in whose turn? Can cell 8 still ask for it?" Let them run `example-4`.
- **No record of asked cells at all.** Ask: "Cell 4 is asked to move. Which light cell does it look at first, and who covers it?" Let them run `example-4`.
- **Giving a turn to the light cells too.** Every domino is then found from both ends. Let them run `two-ones-row`.

## Prerequisites

- Depth-first search on a grid, written as a function that calls itself.
- Turning a row and a column into one cell number, and back.
