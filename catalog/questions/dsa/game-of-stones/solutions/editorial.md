## Count the piles from the bottom

A pile is a win for the player to move if some legal move leaves the opponent a losing pile. The empty pile is a loss, because nobody can move from it. Work upward from there, one pile size at a time.

For a pile of `m` stones, the legal moves are taking 1, or taking any even number from 2 up to `m`. Here is the table for piles of 1 to 5:

| Stones | Winning move | Result |
|---|---|---|
| 1 | take 1, leaves 0 | first player wins |
| 2 | take 2, leaves 0 | first player wins |
| 3 | none: take 1 leaves 2, take 2 leaves 1 | second player wins |
| 4 | take 4, leaves 0 | first player wins |
| 5 | take 2, leaves 3 | first player wins |

## Approach 1: count every pile

For each pile size up to the given one, check every legal move and look up whether the leftover pile is a loss. A pile of `m` needs about `m / 2` moves, so one case costs about n squared work. That's O(n^2) time and O(n) space per case. It's correct, but far too slow for a billion stones.

## Approach 2: check the pattern

An even pile is always a win: take all of it. An odd pile of five or more is a win too: take an even number down to three. Three is the only loss, because both of its moves leave a winning pile. So the second player wins exactly when the pile is three. Each case is one comparison: O(1) time and O(1) extra space.

For the table above, only the pile of 3 gives the second player the win. The pile of 5 is a win for the first player because taking 2 leaves that losing 3.
