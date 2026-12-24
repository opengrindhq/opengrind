A lock has four dials, and each dial shows a digit from 0 to 9. One move turns one dial by one digit, up or down. The dials wrap around: turning 9 up shows 0, and turning 0 down shows 9.

The lock starts at the code `0000`. Some codes are dead ends: if the lock ever shows one, it jams and can't be turned again. The list `deadends` may name a code more than once, and it may name `0000` itself.

<figure data-figure="question"></figure>

Return the fewest moves that make the lock show `target`. Return 0 if it already does, and -1 if no moves can get there without showing a dead end.

## Constraints

- `1 <= deadends.length <= 500`
- `deadends[i].length == 4`
- `target.length == 4`
- `deadends[i]` and `target` consist of digits only.
- `target` is not in `deadends`.
