def find_articulation_points(n: int, edges: list[list[int]]) -> list[int]:
    def count_pieces(removed: int) -> int:
        adj = [[] for _ in range(n)]
        for a, b in edges:
            if a != removed and b != removed:
                adj[a].append(b)
                adj[b].append(a)
        seen = [False] * n
        pieces = 0
        for start in range(n):
            if start == removed or seen[start]:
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
    result = [v for v in range(n) if count_pieces(v) > base]
    return result or [-1]
