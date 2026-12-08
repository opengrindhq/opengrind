def count_paths(n: int, edges: list[list[int]], source: int) -> int:
    adj = [[] for _ in range(n + 1)]
    for a, b in edges:
        adj[a].append(b)
    total = 0
    def walk(v):
        nonlocal total
        total += 1
        for w in adj[v]:
            walk(w)
    walk(source)
    return total % 1000000007
