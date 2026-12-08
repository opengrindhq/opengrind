def min_mismatches(codes: list[str], roads: list[list[int]], target: str) -> int:
    n = len(codes)
    k = len(target) // 3
    adj = [[] for _ in range(n)]
    for a, b in roads:
        adj[a].append(b)
        adj[b].append(a)

    def cost(city, start):
        return sum(codes[city][i] != target[start + i] for i in range(3))

    cur = min(range(n), key=lambda c: cost(c, 0))
    total = cost(cur, 0)
    for t in range(1, k):
        if not adj[cur]:
            return 10 ** 9
        cur = min(adj[cur], key=lambda c: cost(c, 3 * t))
        total += cost(cur, 3 * t)
    return total
