INF = 10**9


def minimum_changes(s: str, k: int) -> int:
    n = len(s)
    # cost[l][r] is the fewest changes that make the piece s[l:r] a semi-palindrome; one letter has no cost.
    cost = [[INF] * (n + 1) for _ in range(n + 1)]
    for l in range(n):
        for r in range(l + 2, n + 1):
            length = r - l
            best = INF
            for d in range(1, length):
                if length % d:
                    continue
                m = length // d
                changes = 0
                for g in range(d):
                    for t in range(m // 2):
                        if s[l + g + t * d] != s[l + g + (m - 1 - t) * d]:
                            changes += 1
                if changes < best:
                    best = changes
            cost[l][r] = best
    # prev[i] is the cheapest cut of the prefix s[:i] into the current number of pieces.
    prev = [0] + [INF] * n
    for _ in range(k):
        cur = [INF] * (n + 1)
        for i in range(1, n + 1):
            cur[i] = min(prev[p] + cost[p][i] for p in range(i))
        prev = cur
    return prev[n]
