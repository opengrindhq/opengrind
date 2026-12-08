def earliest_acquaintance(n: int, logs: list[list[int]]) -> int:
    # Wrong on purpose: assumes the first n - 1 friendships in time order always connect everyone.
    ordered = sorted(logs)
    if len(ordered) < n - 1:
        return -1
    return ordered[n - 2][0]
