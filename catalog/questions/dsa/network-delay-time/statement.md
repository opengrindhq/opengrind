A network has `n` nodes, labelled from 1 to `n`. Each entry `times[i] = [u, v, w]` is a one-way link: it takes `w` time to carry a signal from node `u` to node `v`.

A signal starts at node `k` at time 0. Whenever a node receives the signal, it passes it on along each of its outgoing links straight away.

Return the time at which the last node receives the signal. If some node never receives it, return -1.

## Constraints

- `1 <= k <= n <= 100`
- `1 <= times.length <= 6000`
- `times[i].length == 3`
- `1 <= ui, vi <= n` and `ui != vi`
- `0 <= wi <= 100`
- Each pair `(ui, vi)` appears at most once.
