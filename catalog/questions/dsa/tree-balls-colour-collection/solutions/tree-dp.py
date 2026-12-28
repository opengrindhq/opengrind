def collect_balls(colours: str, edges: list[list[int]], start: int, finish: int) -> int:
    n = len(colours)
    bit = {'R': 1, 'G': 2, 'B': 4}
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    # Root the tree at finish: parent[v] is the next step towards finish.
    parent = [-1] * n
    order = [finish]
    for v in order:
        for w in adj[v]:
            if w != parent[v]:
                parent[w] = v
                order.append(w)

    # The route from start up to finish: its edges are walked once.
    on_route = [False] * n
    v = start
    while v != -1:
        on_route[v] = True
        v = parent[v]

    INF = float('inf')
    # best[v][s]: fewest edges walked inside v's branch to collect exactly the colour set s.
    # At first a branch is only its top node, whose colour takes no walking.
    best = [[INF] * 8 for _ in range(n)]
    for v in range(n):
        best[v][bit[colours[v]]] = 0

    # Join every branch into its parent's, from the bottom up.
    for c in reversed(order[1:]):
        v = parent[c]
        # A route edge is walked once and can't be skipped. A side edge is walked there and back, or skipped.
        step = 1 if on_route[c] else 2
        joined = [INF] * 8 if on_route[c] else best[v][:]
        mine = [s for s in range(8) if best[v][s] < INF]
        brought = [s for s in range(8) if best[c][s] < INF]
        for have in mine:
            for more in brought:
                joined[have | more] = min(joined[have | more], best[v][have] + step + best[c][more])
        best[v] = joined

    walk = best[finish][7]
    if walk == INF:
        return -1
    return int(walk) + 3
