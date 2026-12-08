def find_articulation_points(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: any vertex with two or more edges is called a cut point.
    degree = [0] * n
    for a, b in edges:
        degree[a] += 1
        degree[b] += 1
    found = [v for v in range(n) if degree[v] >= 2]
    return found or [-1]
