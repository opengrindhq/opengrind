There are `n` people, numbered `0` to `n - 1`. Person `0` knows a secret. At time `0` they tell it to person `firstPerson`, so both know it from the start.

You are given a list of meetings. A meeting `[x, y, t]` means that person `x` and person `y` meet at time `t`. If either of them knows the secret at that time, they tell the other, and then both know it.

Telling takes no time. Someone who hears the secret at time `t` can pass it on in another of their meetings at the same time `t`.

The meetings come in no particular order. A person can be in several meetings at one time, and the same two people can meet more than once.

Return everyone who knows the secret after the last meeting, each person once, in any order.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `1 <= meetings.length <= 10^5`
- `meetings[i].length == 3`
- `0 <= x, y <= n - 1` and `x != y` for each meeting `[x, y, t]`
- `1 <= t <= 10^5`
- `1 <= firstPerson <= n - 1`
