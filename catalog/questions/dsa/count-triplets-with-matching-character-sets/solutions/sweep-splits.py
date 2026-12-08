def count_matching_triplets(s: str) -> int:
    n = len(s)
    # right_chains[m]: for pieces starting at m, each set of letters maps to how many ends give that set.
    right_chains = [{} for _ in range(n)]
    first = {}
    for m in range(n - 1, 0, -1):
        first[s[m]] = m
        positions = sorted(first.values())
        mask = 0
        for t, pos in enumerate(positions):
            mask |= 1 << (ord(s[pos]) - ord('a'))
            end = positions[t + 1] if t + 1 < len(positions) else n
            right_chains[m][mask] = end - pos
    total = 0
    last = {}
    for m in range(1, n):
        last[s[m - 1]] = m - 1
        positions = sorted(last.values(), reverse=True)
        mask = 0
        for t, pos in enumerate(positions):
            mask |= 1 << (ord(s[pos]) - ord('a'))
            before = positions[t + 1] if t + 1 < len(positions) else -1
            total += (pos - before) * right_chains[m].get(mask, 0)
    return total
