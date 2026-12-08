There are `n` languages, numbered from 1 to `n`, and `m` users, numbered from 1 to `m`. Each user knows one or more of the languages.

You get `languages`, where `languages[i]` lists the languages that user `i + 1` knows. You also get `friendships`, where each pair `[u, v]` says that users `u` and `v` are friends. Friendship does not carry over: a friend of a friend is not automatically a friend.

Two friends can talk when they both know a common language. Choose a single language and give it to a set of users, so that each of them now knows it. Return the fewest users you must give it to, so that every friendship can talk.

## Constraints

- `2 <= n <= 500`
- `m == languages.length`, and `1 <= m <= 500`
- Each `languages[i]` has between 1 and `n` entries, all distinct, each from 1 to `n`.
- `1 <= friendships.length <= 500`
- Each friendship `[u, v]` has `1 <= u < v <= m`, and no pair appears twice.
