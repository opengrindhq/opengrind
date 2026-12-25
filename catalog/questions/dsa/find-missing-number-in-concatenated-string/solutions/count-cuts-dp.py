def find_missing(s: str) -> int:
    n = len(s)

    def ok(i: int, j: int) -> bool:
        # A piece may start with 0 only when it is the single digit 0.
        return j - i == 1 or s[i] != '0'

    # ways[p][L][k]: (ways to finish, capped at 2; left-out integer) after a piece of length L
    # that ends at p, with k skips used so far. A skip is a step of two.
    ways = [[[(0, 0), (0, 0)] for _ in range(7)] for _ in range(n + 1)]
    for L in range(1, 7):
        ways[n][L][1] = (1, 0)
    for p in range(n - 1, 0, -1):
        for L in range(1, min(6, p) + 1):
            if not ok(p - L, p):
                continue
            v = int(s[p - L:p])
            plain, skip = v + 1, v + 2
            for k in range(2):
                count, skipped = 0, 0
                for M in range(1, 7):
                    if p + M > n or not ok(p, p + M):
                        continue
                    w = int(s[p:p + M])
                    if w == plain:
                        c, m = ways[p + M][M][k]
                        if c:
                            count += c
                            skipped = m
                    elif w == skip and k == 0:
                        c, _ = ways[p + M][M][1]
                        if c:
                            count += c
                            skipped = plain
                ways[p][L][k] = (min(count, 2), skipped)
    total, answer = 0, 0
    for first in range(1, min(6, n) + 1):
        if not ok(0, first):
            continue
        c, m = ways[first][first][0]
        if c:
            total += c
            answer = m
    return answer if total == 1 else -1
