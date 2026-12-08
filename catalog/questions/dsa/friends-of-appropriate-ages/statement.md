A social site has a list of people, and each person has an age. Person `x` may send a friend request to person `y` when `x` and `y` are different people, unless one of these is true:

- `y` is at most seven plus half of `x`'s age.
- `y` is older than `x`.
- `y` is over 100 and `x` is under 100.

Requests go one way only. If `x` sends one to `y`, `y` does not have to send one back. Two people of the same age can each send a request to the other, as long as that age passes the rules above (it does from age 15 up, but not at 14 or below).

Return the total number of friend requests sent.

## Constraints

- `1 <= ages.length <= 2 * 10^4`
- `1 <= ages[i] <= 120`
