def max_num_edges_to_remove(n, edges):
    def find(parent, x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    total_used = 0
    for kinds in ((1, 3), (2, 3)):
        parent = list(range(n + 1))
        groups = n
        used = 0
        for kind, u, v in edges:
            if kind in kinds:
                ru, rv = find(parent, u), find(parent, v)
                if ru != rv:
                    parent[ru] = rv
                    groups -= 1
                    used += 1
        if groups != 1:
            return -1
        total_used += used
    return len(edges) - total_used
