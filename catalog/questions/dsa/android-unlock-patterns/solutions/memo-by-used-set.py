from functools import lru_cache


def count_patterns(m, n):
    # middle[a][b]: the dot a line from a to b passes over, or 0 when it passes over none.
    middle = [[0] * 10 for _ in range(10)]
    for a in range(1, 10):
        for b in range(1, 10):
            ra, ca = divmod(a - 1, 3)
            rb, cb = divmod(b - 1, 3)
            if a != b and (ra + rb) % 2 == 0 and (ca + cb) % 2 == 0:
                middle[a][b] = (ra + rb) // 2 * 3 + (ca + cb) // 2 + 1

    @lru_cache(maxsize=None)
    def ways(used, cur):
        # counts[t]: how many ways there are to add exactly t more dots after cur.
        counts = [1] + [0] * 9
        for nxt in range(1, 10):
            if used >> nxt & 1:
                continue
            mid = middle[cur][nxt]
            if mid and not used >> mid & 1:
                continue
            after = ways(used | 1 << nxt, nxt)
            for t in range(9):
                counts[t + 1] += after[t]
        return tuple(counts)

    total = 0
    for length in range(m, n + 1):
        for start in range(1, 10):
            total += ways(1 << start, start)[length - 1]
    return total
