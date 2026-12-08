def distance_limited_paths_exist(n, edge_list, queries):
    parent = list(range(n))

    def root(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    edges = sorted(edge_list, key=lambda e: e[2])
    order = sorted(range(len(queries)), key=lambda i: queries[i][2])
    answer = [False] * len(queries)
    k = 0
    for qi in order:
        p, q, limit = queries[qi]
        while k < len(edges) and edges[k][2] <= limit:
            u, v, _ = edges[k]
            parent[root(u)] = root(v)
            k += 1
        answer[qi] = root(p) == root(q)
    return answer
