def min_operations(s1: str, s2: str, x: int) -> int:
    diffs = [i for i in range(len(s1)) if s1[i] != s2[i]]
    if len(diffs) % 2:
        return -1

    def cheapest(rest):
        # The least cost that clears every difference in `rest`.
        if not rest:
            return 0
        first = rest[0]
        best = None
        for i in range(1, len(rest)):
            partner = rest[i]
            cost = min(x, partner - first)
            others = rest[1:i] + rest[i + 1:]
            after = cheapest(others)
            total = cost + after
            if best is None or total < best:
                best = total
        return best

    return cheapest(diffs)
