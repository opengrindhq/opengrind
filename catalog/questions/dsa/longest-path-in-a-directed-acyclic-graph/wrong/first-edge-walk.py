def longest_path(vertices: int, edges: list[list[int]], source: int) -> int:
    # Wrong on purpose: always follow the first edge listed out of the current vertex.
    first = {}
    for x, y in edges:
        if x not in first:
            first[x] = y
    steps = 0
    v = source
    while v in first:
        v = first[v]
        steps += 1
    return steps
