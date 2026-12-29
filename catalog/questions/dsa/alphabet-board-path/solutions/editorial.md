## Search the board for each letter

The cursor has to visit the letters of `target` in order. So the work splits into short trips, each from one letter to the next. The hard part is that the board isn't a full rectangle, and a trip must never step off it.

The careful way is to search. Start from the square under the cursor and check the squares nearest to it first. Each time a new square is found, write down the keys that reach it. Stop when the wanted letter is checked. This is breadth-first search.

The picture below types `gb`. Watch the blue squares: they are found but not checked yet, and they wait in order of distance.

<figure data-figure="spread"></figure>

It is correct. The search only moves to squares that exist, and it checks nearer squares before farther ones. So the first time it checks the wanted letter, it has a shortest trip.

But one trip may check all 26 squares, only to find a letter whose place we already know. That is O(26 n) time for `n` letters.

## Walk from letter to letter

We can work out where a letter is. Number the letters from 0 for `a`. Dividing by 5 gives the row, and the remainder gives the column.

A key crosses one row or one column. So a trip needs at least the rows between the two letters plus the columns between them. A route with one turn uses exactly that many: all the moves one way, then all the moves the other way. No search is needed.

There are two such routes, and they differ only in where they turn. The picture below always goes up or down first. Watch where it turns on the way to `z`.

<figure data-figure="missing-square"></figure>

So the order doesn't change the length, but it can decide whether the route stays on the board. The first five rows are full, so between their letters either order works. Only `z` needs care:

- **Going to `z`:** sideways first, to the first column, then down.
- **Leaving `z`:** up first, then sideways.

Up or down first already handles leaving `z`. So we use that order for every letter except `z`, and swap it for `z`. The picture below types `mezzo`, which meets every case.

<figure data-figure="walk"></figure>

### Why it's right

Each trip is as short as it can be, and the trips can't share keys, because every letter must be added in order. So the whole sequence is as short as possible.

Every square on the way exists too. A route between full rows stays inside them. The route to `z` runs along a full row and then down the first column, which has all six rows. The route from `z` goes up that same column first.

Two near-misses break this. Always going up or down first fails on `bz`. Always going sideways first fails on `zebra`, where the first key from `z` to `e` would be `R`, and no square is there.

### Cost

A trip has at most nine moves, such as `e` to `z`, and then one `!`. So the work for each letter is constant, and the time is O(n). The answer itself takes O(n) space. Beyond it, we keep only the cursor's row and column.
