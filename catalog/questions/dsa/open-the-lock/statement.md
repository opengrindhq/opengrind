A combination lock has four dials. Each dial shows one digit from 0 to 9, and a dial wraps around: turning a 9 up shows 0, and turning a 0 down shows 9. One move turns a single dial by one digit, in either direction.

The lock starts at the code `0000`. Some codes are dead ends. If the lock ever shows a dead end, it jams and can no longer be turned. The starting code can itself be a dead end.

Given the list of dead-end codes and a target code, return the fewest moves needed to make the lock show the target. Return -1 if the target cannot be reached without passing through a dead end.

## Constraints

- `1 <= deadends.length <= 500`
- `deadends[i].length == 4`
- `target.length == 4`
- `target` is not in `deadends`.
- `deadends[i]` and `target` consist of digits only.
