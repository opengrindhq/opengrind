def max_num_edges_to_remove(n, edges):
    parent = list(range(n + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    groups = n
    kept = 0
    # One grouping for both travellers, shared roads considered first.
    for kind, u, v in sorted(edges, key=lambda e: -e[0]):
        ru, rv = find(u), find(v)
        if ru != rv:
            parent[ru] = rv
            groups -= 1
            kept += 1
    if groups != 1:
        return -1
    return len(edges) - kept
