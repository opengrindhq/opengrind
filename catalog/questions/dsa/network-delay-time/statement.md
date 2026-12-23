A network has `n` nodes, labelled from 1 to `n`. Each entry `times[i] = [u, v, w]` is a one-way link. A signal takes `w` time to travel along it from node `u` to node `v`.

A signal starts at node `k` at time 0. When a node first receives the signal, it sends it on along all its outgoing links at once.

Return the time at which the last node receives the signal. If some node never receives it, return -1.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`
- `1 <= k <= n`
- `1 <= times.length <= 6000`
- `times[i].length == 3`
- `1 <= u, v <= n` and `u != v`
- `0 <= w <= 100`, and every `w` is an integer
- Each pair `(u, v)` appears at most once, but `(u, v)` and `(v, u)` may both appear.
