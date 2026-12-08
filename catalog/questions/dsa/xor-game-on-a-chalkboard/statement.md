A chalkboard starts with a list of whole numbers. Each number is at least `0` and less than `2^16`.

Alice and Bob take turns, and Alice goes first. On a turn, a player erases exactly one number from the board. The XOR of the board is the bitwise XOR of every number still on it. A board with no numbers has XOR `0`.

Two rules decide the game:

- A player whose erase leaves the board with XOR `0` loses.
- A player who starts a turn while the board's XOR is already `0` wins.

Both players play as well as they can. Return true if Alice wins, and false if Bob wins.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] < 2^16`
