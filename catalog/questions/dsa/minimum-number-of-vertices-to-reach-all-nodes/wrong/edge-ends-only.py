def find_smallest_set_of_vertices(n, edges):
    # Wrong on purpose: only nodes that appear in some link are looked at.
    named = set()
    pointed_at = set()
    for u, v in edges:
        named.add(u)
        named.add(v)
        pointed_at.add(v)
    return sorted(v for v in named if v not in pointed_at)
