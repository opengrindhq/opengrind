You are given `ages`, the ages of the people on a social site. Person `x` sends a friend request to every other person `y`, unless at least one of these is true:

- `ages[y]` is at most half of `ages[x]` plus 7.
- `ages[y]` is greater than `ages[x]`.
- `ages[y]` is over 100 and `ages[x]` is under 100.

Do not round the half: for an asker of 25 the limit is 19.5.

A request goes one way. If `x` sends one to `y`, `y` sends one back only if the rules allow that too. Several people can have the same age, and nobody sends a request to themselves.

Return the total number of requests sent.

<figure data-figure="question"></figure>

## Constraints

- `1 <= ages.length <= 2 * 10^4`
- `1 <= ages[i] <= 120`
