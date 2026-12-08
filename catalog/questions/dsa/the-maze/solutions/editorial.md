## Search the resting places

The ball only ever stops at the end of a roll, so the only cells worth visiting are resting places. Start from the start cell. From a resting place, roll in each of the four directions. Each roll ends at the last empty cell before a wall, and that cell is the next resting place. Keep a set of the resting places already seen, so each one is searched once. If the destination shows up as a resting place, the answer is yes. If the search runs out, the answer is no.

Rolling past a cell is not stopping on it, so a cell in the middle of a roll is never added. The walls on the border make every roll end.

On the first example, `start = [1, 1]` and `destination = [3, 3]`:

| Resting place | Roll | Next resting place |
|---|---|---|
| (1, 1) | down | (3, 1), against the bottom wall |
| (1, 1) | right | (1, 3), against the right wall |
| (3, 1) | right | (3, 3), the destination |

The search reaches (3, 3), so the answer is yes.

There are at most `m n` resting places. Each one makes four rolls of at most `m + n` cells each, so the time is O(m n (m + n)), and the seen set takes O(m n) space.
