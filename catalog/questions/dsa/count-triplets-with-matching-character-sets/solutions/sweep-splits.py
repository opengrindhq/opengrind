def group_right_pieces(s: str) -> list[dict]:
    n = len(s)
    # right_groups[m]: for right pieces starting at m, each set of letters maps to the first end
    # that gives it and to how many ends give it.
    right_groups = [{} for _ in range(n)]
    first = {}  # letter -> its nearest position at or after m
    for m in range(n - 1, 0, -1):
        first[s[m]] = m
        positions = sorted(first.values())
        mask = 0
        for t, pos in enumerate(positions):
            mask |= 1 << (ord(s[pos]) - ord('a'))
            after = positions[t + 1] if t + 1 < len(positions) else n
            size = after - pos
            right_groups[m][mask] = (pos, size)
    return right_groups


def count_matching_triplets(s: str) -> int:
    n = len(s)
    right_groups = group_right_pieces(s)
    total = 0
    last = {}  # letter -> its nearest position before m
    for m in range(1, n):
        last[s[m - 1]] = m - 1
        positions = sorted(last.values(), reverse=True)
        mask = 0
        for t, pos in enumerate(positions):
            mask |= 1 << (ord(s[pos]) - ord('a'))
            before = positions[t + 1] if t + 1 < len(positions) else -1
            starts = pos - before
            from_k, ends = right_groups[m].get(mask, (m, 0))
            triples = starts * ends
            total += triples
    return total
