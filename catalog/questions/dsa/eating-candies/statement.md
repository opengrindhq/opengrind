There is a row of candies, numbered from left to right. Candy `i` has size `sizes[i]`.

Two players take turns. The left player moves first, then the right player, and they alternate after that.

The first move belongs to the left player, who takes exactly one candy from the left end.

On every later move, the player whose turn it is takes candies from their own end of the row, one at a time. They stop as soon as the total size they have taken in this move is strictly greater than the total size the other player took in their previous move. They take the fewest candies that do this.

If the candies left in the row can't push the total past the other player's last total, the player takes every remaining candy and the game ends.

The game also ends as soon as no candies are left.

Return three numbers in this order: the number of moves made, the total size of the candies the left player took, and the total size of the candies the right player took. A final move that takes all the remaining candies counts as a move.

Return them as a list: `[moves, left_total, right_total]`.

## Constraints

- `1 <= sizes.length <= 100000`
- `1 <= sizes[i] <= 10000`
