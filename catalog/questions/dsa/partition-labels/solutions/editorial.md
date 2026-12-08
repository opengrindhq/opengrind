## Grow each piece until it closes

Start a piece at the first letter that is not yet placed. Every copy of each letter in the piece must sit inside it, so for each letter inside, look up its last copy in the whole string and stretch the piece to reach it. Keep going over the letters until the piece stops growing. Then cut, and start the next piece after it.

This is correct, because a piece is only cut once every letter inside it has all its copies inside it. The cost is that each letter lookup scans the string. The piece can grow by up to `n` positions, and each position costs a scan of up to `n`. For 500 letters that is about 250,000 steps. That is fast enough at this size, so it is a fair answer. But the time is O(n²), and the space is O(1).

## Last position of each letter, one sweep

Record where each letter last appears. Then walk from the left. Keep a reach: the furthest last position of any letter passed so far. A piece can end only where the walk has reached its reach, because every letter before that point has all its copies before it.

Take `xyzxyzw`. The last positions are x at 3, y at 4, z at 5, and w at 6. The walk goes:

- Position 0, x: reach is 3.
- Position 1, y: reach is 4.
- Position 2, z: reach is 5.
- Positions 3 and 4, x and y: reach stays 5.
- Position 5, z: the walk meets its reach, so cut. The piece has length 6.
- Position 6, w: reach is 6, so cut. The piece has length 1.

The answer is `[6, 1]`.

The time is O(n), one pass for the last positions and one for the walk. The space is one slot per letter.
