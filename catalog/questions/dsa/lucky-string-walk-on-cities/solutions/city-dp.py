def min_mismatches(codes: list[str], roads: list[list[int]], target: str) -> int:
    n = len(codes)
    k = len(target) // 3
    adj = [[] for _ in range(n)]
    for a, b in roads:
        adj[a].append(b)
        adj[b].append(a)
    inf = float("inf")

    def cost(city, start):
        return sum(codes[city][i] != target[start + i] for i in range(3))

    # first[c]: letters city c gets wrong in the first block.
    first = [cost(c, 0) for c in range(n)]
    best = first
    for t in range(1, k):
        nxt = [inf] * n
        for c in range(n):
            # The smallest count among the cities the walk can come from.
            reach = min((best[p] for p in adj[c]), default=inf)
            if reach < inf:
                wrong = cost(c, 3 * t)
                nxt[c] = reach + wrong
        best = nxt
    return min(best)
