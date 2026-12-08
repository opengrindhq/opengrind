## Walk the beam to the first corner

Unfold the room: each time the beam crosses a wall, picture the room copied across that wall, so the beam runs in a straight line. Start with one room width across. After each width, check whether the beam is on a corner. The first time it is, count the widths across and the widths up. An even count across means the copied room has returned to the west side, and an odd count means the east side. The same rule applies to the count up and the north side.

This takes at most `p` steps, so it is O(p) time and O(1) space. That is fast here, but the answer depends on a shortcut the walk hides.

## Divide out the common factor, then check parity

The beam is on a corner when `across * q` is a multiple of `p`. Dividing `p` and `q` by their greatest common divisor `g` leaves two numbers with no common factor. The first corner comes after `p / g` widths across and `q / g` up. Those two reduced counts cannot both be even, so the answer comes from parity alone:

- An even count across gives receptor 2.
- An odd count across and an even count up give receptor 0.
- Otherwise the answer is receptor 1.

The gcd takes O(log p) time, so the whole answer is O(log p) time and O(1) space.

Take `p = 4` and `q = 3`. The walk checks 1 width (3 is not a multiple of 4), 2 widths (6 is not), 3 widths (9 is not), and 4 widths (12 is). The beam has crossed 4 widths across and 3 up. The count across is even, so the answer is 2. The shortcut gives the same answer: the gcd is 1, the reduced count across is 4, which is even.
