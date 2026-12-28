There are `n` languages, numbered 1 to `n`, and `m` users, numbered 1 to `m`. `languages[i]` lists the languages that user `i + 1` knows.

`friendships` lists pairs of friends. Each pair `[u, v]` means users `u` and `v` are friends. A friend of a friend is not automatically a friend.

Two friends can talk when they know a language in common. The picture shows the fourth example, where some friends can talk and some can't.

<figure data-figure="question"></figure>

Choose one language and teach it to as many users as you like. Return the fewest users you must teach so that every pair of friends can talk. If they all can already, return 0.

## Constraints

- `2 <= n <= 500`
- `m == languages.length` and `2 <= m <= 500`
- Each `languages[i]` has 1 to `n` entries, all different, each from 1 to `n`.
- `1 <= friendships.length <= 500`
- Each friendship `[u, v]` has `1 <= u < v <= m`, and no pair appears twice.
