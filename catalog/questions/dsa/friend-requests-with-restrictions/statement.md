A network has `n` people, labeled from 0 to `n - 1`. There are no friendships at the start.

Some pairs are forbidden. `restrictions` lists pairs `[x, y]` that must never be linked, either directly or through a chain of friends.

`requests` lists friend requests `[u, v]`, which arrive in order. A request is accepted when `u` and `v` can become friends without linking any forbidden pair. An accepted request makes the two people friends for every later request. A refused request changes nothing. A request between two people who are already linked is accepted, because it links nothing new.

Return a list with one boolean per request: `true` when it was accepted, and `false` when it was refused.

## Constraints

- `2 <= n <= 1000`
- `0 <= restrictions.length <= 1000`
- `restrictions[i].length == 2`, and `0 <= x, y <= n - 1` with `x != y`
- `1 <= requests.length <= 1000`
- `requests[j].length == 2`, and `0 <= u, v <= n - 1` with `u != v`
