def find_redundant_connection(edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: returns the first edge whose two ends both appeared in earlier edges.
    seen = set()
    for a, b in edges:
        if a in seen and b in seen:
            return [a, b]
        seen.add(a)
        seen.add(b)
    return []
