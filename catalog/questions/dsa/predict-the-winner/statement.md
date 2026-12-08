You are given an array of non-negative integers. Two players play a game with it. The first player moves first, and the players alternate.

On each turn, a player takes either the first or the last number still left in the array and adds it to their own score. The game ends when the array is empty.

Both players want the highest final score they can get, and both play as well as they can.

Return `true` if the first player finishes with a score at least as high as the second player's. A tie counts as a win for the first player.

## Constraints

- `1 <= nums.length <= 20`
- `0 <= nums[i] <= 10^7`
