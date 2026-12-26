def second_minimum(n: int, edges: list[list[int]], time: int, change: int) -> int:
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    # Intersections reachable with exactly k roads, for k = 0, 1, 2, ... until two road counts reach n.
    reachable = {1}
    counts = []
    k = 0
    while len(counts) < 2:
        if n in reachable:
            counts.append(k)
        reachable = {v for u in reachable for v in adj[u]}
        k += 1
    # The lights depend only on how many roads have been crossed, so walk that many roads.
    t = 0
    for road in range(1, counts[1] + 1):
        phase = t // change
        leave = t if phase % 2 == 0 else (phase + 1) * change  # an odd phase is red: wait for green
        t = leave + time
    return t
