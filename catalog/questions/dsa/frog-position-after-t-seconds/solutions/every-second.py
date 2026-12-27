def frog_position(n, edges, t, target):
    adj = [[] for _ in range(n + 1)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    came_from = [0] * (n + 1)
    # chance[v]: how likely the frog is to be on v now.
    chance = [0.0] * (n + 1)
    chance[1] = 1.0
    for second in range(1, t + 1):
        later = [0.0] * (n + 1)
        for v in range(1, n + 1):
            if chance[v] == 0:
                continue
            ways = len(adj[v]) - (0 if v == 1 else 1)
            if ways == 0:
                # A dead end: the frog stays, and so does its chance.
                later[v] = chance[v]
                continue
            for w in adj[v]:
                if w != came_from[v]:
                    came_from[w] = v
                    later[w] = chance[v] / ways
        chance = later
    return chance[target]
