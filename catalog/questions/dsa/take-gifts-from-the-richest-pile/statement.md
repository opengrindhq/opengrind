Piles of gifts sit in a row. The array `gifts` holds the number of gifts in each pile.

Each second, one move happens. The richest pile is the one with the greatest count. When two or more piles share that greatest count, either of them may be chosen. The chosen pile's count is replaced by the floor of its square root, and the gifts it loses are taken away.

Return the total number of gifts left in all piles after `k` seconds.

## Constraints

- `1 <= gifts.length <= 10^3`
- `1 <= gifts[i] <= 10^9`
- `1 <= k <= 10^3`
