## Pick the largest total K times on each top call

Points arrive one call at a time, and the same player can score again and again. But `top` asks about players, not calls. So the first job is to keep one number for each player: the total.

A map from player to total does this. `addScore` reads the player's total, zero for someone new, and stores the bigger one. `reset` stores zero.

Now `top` has to find the K highest totals. The simplest way picks them one at a time. Copy the totals and read them all to find the highest. Add it to the sum, and mark it in the copy so it can't be picked again. Do this K times.

The picture below runs `top(3)` on five players. Each pick fills a row of the grid, because it reads every total.

<figure data-figure="pick-again"></figure>

Two players have 9 there, and both count. So a pick marks one place in the copy, not every equal total.

This is correct, but the same totals are read again for each pick. That is O(K × n) time per `top` call for n players, and O(n) space. With 500 players, 500 calls of `top(500)` read totals 125 million times.

## Sort the totals on each top call

Each pick looks for the next highest total, and starts from nothing every time. If the totals were already in order, the next highest would be the next one along. So put them in order once per `top` call, from highest to lowest, and add up the first K.

The picture below makes every call of the first example. Watch player 7 score twice and still have one total. Then watch what `reset(3)` does to the next `top(2)`.

<figure data-figure="sort-once"></figure>

An add or a reset changes one total and does nothing else. The order is worked out fresh inside `top`, so it can never be out of date.

### Why it is correct

Each player has exactly one total, so no player can be counted twice. Once the totals are sorted, every total after the first K is no higher than any of the first K. Swapping one in can't raise the sum. A tie at the edge doesn't matter, because equal totals add the same amount.

The common mistake is to store each `addScore` as an entry of its own. The picture below runs that idea on `trap-repeat-adds`, where one player scores 10 three times.

<figure data-figure="split-score-trap"></figure>

`top(1)` returns 10, but the answer is 30. No single entry holds the player's total. With more players, one player's entries can also fill several of the K places and leave better players out.

Two smaller slips are common. Sorting from lowest to highest and taking the first K adds the weakest players, which `trap-takes-best-players` catches. Replacing a total instead of adding to it loses the earlier points, which `trap-later-score-counts` catches.

### Cost

`addScore` and `reset` are O(1) on average, one lookup and one write in the map. `top` sorts n totals, so it is O(n log n) for n players, whatever K is. The map and the sorted copy hold one number per player, so space is O(n).

There can't be more players than calls, so n is at most 1000 here. A fresh sort on each `top` is fast enough.
