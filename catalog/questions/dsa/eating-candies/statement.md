Candies lie in a row, numbered from left to right starting at 0. Candy `i` has size `sizes[i]`, and sizes can repeat. Two players eat them from opposite ends: the left player takes from the left end, and the right player from the right end.

<figure data-figure="question"></figure>

- The left player moves first and takes exactly one candy. After that, the players take turns.
- On every later move, the player takes candies one at a time from their own end. They stop as soon as the total size taken in this move is **strictly greater** than the total size of the other player's last move.
- If all the candies left can't beat that total, the player takes them all.
- The game ends when no candies are left.

Return a list of three numbers, `[moves, left_total, right_total]`: how many moves were made, the total size the left player took, and the total size the right player took. A last move that only takes what is left counts as a move.

## Constraints

- `1 <= sizes.length <= 100000`
- `1 <= sizes[i] <= 10000`
