def max_num_edges_to_remove(n, edges):
    def reaches_all(chosen, kinds):
        parent = list(range(n + 1))

        def find(x):
            while parent[x] != x:
                parent[x] = parent[parent[x]]
                x = parent[x]
            return x

        groups = n
        for kind, u, v in chosen:
            if kind in kinds:
                ru, rv = find(u), find(v)
                if ru != rv:
                    parent[ru] = rv
                    groups -= 1
        return groups == 1

    m = len(edges)
    fewest = None
    for mask in range(1 << m):
        chosen = [edges[i] for i in range(m) if ((mask >> i) & 1)]
        size = len(chosen)
        if fewest is not None and size >= fewest:
            continue
        alice_ok = reaches_all(chosen, (1, 3))
        bob_ok = reaches_all(chosen, (2, 3))
        if alice_ok and bob_ok:
            fewest = size
    if fewest is None:
        return -1
    return m - fewest
