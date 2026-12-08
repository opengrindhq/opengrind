## Count the flips for each bit

The OR of two numbers has one binary digit per position. Each position depends only on the digit at that position in `a`, `b` and `c`. So the positions can be handled one at a time, and their costs added.

There are two cases for a position.

- If `c` has a `0` there, the OR must be `0`, so both `a` and `b` must hold a `0`. Each `1` among them is one flip.
- If `c` has a `1` there, at least one of `a` and `b` must hold a `1`. If neither does, one flip sets one of them. If one already does, no flip is needed.

A value up to 10⁹ fits in 30 binary digits, so the loop has a fixed length. The time is O(1) and the space is O(1).

Take `a = 12`, `b = 10` and `c = 2`. In binary, 12 is `1100`, 10 is `1010` and c is `0010`. Working from the top:

| Position | a | b | c | Case | Flips |
|---|---|---|---|---|---|
| 3 | 1 | 1 | 0 | c has 0, both must clear | 2 |
| 2 | 1 | 0 | 0 | c has 0, a must clear | 1 |
| 1 | 0 | 1 | 1 | c has 1, b already has it | 0 |
| 0 | 0 | 0 | 0 | c has 0, nothing set | 0 |

The total is 3.
