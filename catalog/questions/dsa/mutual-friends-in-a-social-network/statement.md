A social network has `n` people, numbered from 0 to `n - 1`. `friends[i]` lists the people that person `i` is friends with, in no particular order. Friendship is mutual: if `j` is in `friends[i]`, then `i` is in `friends[j]`.

Given two different people `a` and `b`, return the people who are friends with both of them, sorted in ascending order. If they share no friends, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100,000`
- `0 <= friends[i][k] < n`
- `0 <= a, b < n` and `a != b`
- A person is never their own friend, and no friend is listed twice in one list.
- The total length of all the friend lists is at most 200,000.
