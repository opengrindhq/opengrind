def find_missing(s: str) -> int:
    n = len(s)

    def ok(i: int, j: int) -> bool:
        # A piece may start with 0 only when it is the single digit 0.
        return j - i == 1 or s[i] != '0'

    # ways[p][L][k]: (count capped at 2, skipped value) for finishing after a piece of length L
    # that ends at p, with k skips used so far.
    ways = [[[(0, 0), (0, 0)] for _ in range(7)] for _ in range(n + 1)]
    for L in range(1, 7):
        ways[n][L][1] = (1, 0)
    for p in range(n - 1, 0, -1):
        for L in range(1, min(6, p) + 1):
            if not ok(p - L, p):
                continue
            v = int(s[p - L:p])
            for k in range(2):
                count, skipped = 0, 0
                for M in range(1, 7):
                    if p + M > n or not ok(p, p + M):
                        continue
                    w = int(s[p:p + M])
                    if w == v + 1:
                        c, m = ways[p + M][M][k]
                        if c:
                            count += c
                            skipped = m
                    elif w == v + 2 and k == 0:
                        c, _ = ways[p + M][M][1]
                        if c:
                            count += c
                            skipped = v + 1
                ways[p][L][k] = (min(count, 2), skipped)
    total, answer = 0, 0
    for L in range(1, min(6, n) + 1):
        if not ok(0, L):
            continue
        c, m = ways[L][L][0]
        if c:
            total += c
            answer = m
    return answer if total == 1 else -1
