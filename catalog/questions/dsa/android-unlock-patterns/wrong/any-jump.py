from functools import lru_cache


def count_patterns(m, n):
    # Wrong on purpose: a move never checks the dot in the middle, so any unused dot may follow the current one.
    @lru_cache(maxsize=None)
    def ways(used, cur):
        counts = [1] + [0] * 9
        for nxt in range(1, 10):
            if used >> nxt & 1:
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
