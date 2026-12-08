def find_bridges(n: int, edges: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: an edge counts as a bridge only when one of its ends has no other edge.
    degree = [0] * n
    for a, b in edges:
        degree[a] += 1
        degree[b] += 1
    found = [[min(a, b), max(a, b)] for a, b in edges if degree[a] == 1 or degree[b] == 1]
    found.sort()
    return found
