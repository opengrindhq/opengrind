A network has `n` people, numbered from 0 to `n - 1`. At the start, nobody is friends with anybody.

Two people are linked when they are friends, or when a chain of friends leads from one to the other. Each pair `[x, y]` in `restrictions` is forbidden: `x` and `y` must never be linked.

Each pair `[u, v]` in `requests` is a friend request. Handle them in order:

- Accept the request if making `u` and `v` friends links no forbidden pair. They stay friends for every later request.
- Otherwise refuse it. A refused request changes nothing.

A request between two people who are already linked is accepted, because it links nobody new.

Return a list with one boolean per request, in order: `true` if it was accepted, `false` if it was refused.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 1000`
- `0 <= restrictions.length <= 1000`
- `restrictions[i].length == 2`, and `0 <= x, y <= n - 1` with `x != y`
- `1 <= requests.length <= 1000`
- `requests[j].length == 2`, and `0 <= u, v <= n - 1` with `u != v`
- A pair may repeat, in either order, in both lists.
