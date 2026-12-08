def min_mismatches(codes: list[str], roads: list[list[int]], target: str) -> int:
    n = len(codes)
    k = len(target) // 3
    adj = [[] for _ in range(n)]
    for a, b in roads:
        adj[a].append(b)
        adj[b].append(a)
    inf = 10 ** 9

    def cost(city, start):
        return sum(codes[city][i] != target[start + i] for i in range(3))

    best = [cost(c, 0) for c in range(n)]
    for t in range(1, k):
        nxt = [inf] * n
        for c in range(n):
            reach = min((best[p] for p in adj[c]), default=inf)
            if reach < inf:
                nxt[c] = reach + cost(c, 3 * t)
        best = nxt
    return min(best)
