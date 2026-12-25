def find_center(edges):
    degree = {}
    for u, v in edges:
        u_count = degree.get(u, 0) + 1
        v_count = degree.get(v, 0) + 1
        degree[u] = u_count
        degree[v] = v_count
    center = max(degree, key=degree.get)
    return center
