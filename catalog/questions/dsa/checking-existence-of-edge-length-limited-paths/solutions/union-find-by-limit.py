def distance_limited_paths_exist(n, edge_list, queries):
    parent = list(range(n))

    def root(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    edges = sorted(edge_list, key=lambda e: e[2])
    # Query numbers, smallest limit first. The numbers say where each answer belongs.
    order = sorted(range(len(queries)), key=lambda i: queries[i][2])
    answer = [False] * len(queries)
    k = 0
    for qi in order:
        p, q, limit = queries[qi]
        # Edges joined for smaller limits stay joined, so k never moves back.
        while k < len(edges) and edges[k][2] < limit:
            u, v, dist = edges[k]
            root_u, root_v = root(u), root(v)
            parent[root_u] = root_v
            k += 1
        root_p, root_q = root(p), root(q)
        answer[qi] = root_p == root_q
    return answer
