INF = 10**9


def minimum_changes(s: str, k: int) -> int:
    # Slip: a piece is only priced as a plain palindrome (d = 1), so the other divisors are never tried.
    n = len(s)
    cost = [[INF] * (n + 1) for _ in range(n + 1)]
    for l in range(n):
        for r in range(l + 2, n + 1):
            piece = s[l:r]
            length = r - l
            cost[l][r] = sum(1 for t in range(length // 2) if piece[t] != piece[length - 1 - t])
    prev = [0] + [INF] * n
    for _ in range(k):
        cur = [INF] * (n + 1)
        for i in range(1, n + 1):
            cur[i] = min(prev[p] + cost[p][i] for p in range(i))
        prev = cur
    return prev[n]
