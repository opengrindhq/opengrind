You are given a list of pile sizes, `stones`. Each pile is a separate game between two players, who take turns. The first player always moves first.

On a turn, a player takes exactly one stone, or any even number of stones (2, 4, 6, and so on). They can't take more stones than the pile has.

<figure data-figure="question"></figure>

A player who has no stones left to take on their turn loses, and the other player wins. Both players play as well as they can.

For each pile, return `"First"` if the first player wins, or `"Second"` if the second player wins. Return the answers in the same order as the piles.

## Constraints

- `1 <= len(stones) <= 10^5`
- `1 <= stones[i] <= 10^9`
