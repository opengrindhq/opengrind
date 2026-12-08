There is a pile of stones for each test case. Two players take turns, and the first player always goes first.

On a turn, a player takes either exactly one stone, or an even number of stones (2, 4, 6, and so on), as long as enough stones remain. A player who cannot move loses, and the other player wins. Both players play as well as they can.

For each pile, return `First` if the first player wins, or `Second` if the second player wins. Results come back in the same order as the piles.

## Constraints

- `1 <= len(stones) <= 10^5`
- `1 <= stones[i] <= 10^9`
