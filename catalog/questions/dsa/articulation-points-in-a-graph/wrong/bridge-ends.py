def find_articulation_points(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: confuses cut points with the two ends of every bridge.
    def count_pieces(skip_edge: int) -> int:
        adj = [[] for _ in range(n)]
        for idx, (a, b) in enumerate(edges):
            if idx != skip_edge:
                adj[a].append(b)
                adj[b].append(a)
        seen = [False] * n
        pieces = 0
        for start in range(n):
            if seen[start]:
                continue
            pieces += 1
            seen[start] = True
            stack = [start]
            while stack:
                v = stack.pop()
                for to in adj[v]:
                    if not seen[to]:
                        seen[to] = True
                        stack.append(to)
        return pieces

    base = count_pieces(-1)
    ends = set()
    for idx, (a, b) in enumerate(edges):
        if a != b and count_pieces(idx) > base:
            ends.add(a)
            ends.add(b)
    return sorted(ends) or [-1]
