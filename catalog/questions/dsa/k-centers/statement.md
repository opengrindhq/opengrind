Imagine `n` towns, labelled 0 through `n - 1`. `dist` is a square table where `dist[a][b]` gives how far apart towns `a` and `b` are. The table is mirrored across its diagonal, and each town is at zero from itself.

Pick exactly `k` distinct towns to host a server. Each town is served by whichever host is nearest to it. A host is served at distance zero, so the hosts add nothing to the worst case.

Return the smallest possible value of the worst service distance over all towns, when the hosts are chosen well.

## Constraints

- `1 <= k <= n <= 12`
- `dist[i][j] == dist[j][i]` and `dist[i][i] == 0`
- `0 <= dist[i][j] <= 10^4`