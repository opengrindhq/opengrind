def minimum_string(a: str, b: str, c: str) -> str:
    def join(left: str, right: str) -> str:
        # Reuse what is already there, and overlap as much as the two ends allow.
        if right in left:
            return left
        for k in range(min(len(left), len(right)), 0, -1):
            if left.endswith(right[:k]):
                return left + right[k:]
        return left + right

    orders = [(a, b, c), (a, c, b), (b, a, c), (b, c, a), (c, a, b), (c, b, a)]
    best = None
    for x, y, z in orders:
        pair = join(x, y)
        candidate = join(pair, z)
        if best is None or (len(candidate), candidate) < (len(best), best):
            best = candidate
    return best
