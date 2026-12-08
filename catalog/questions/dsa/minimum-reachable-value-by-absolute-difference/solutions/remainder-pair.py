def min_reachable(a: int, b: int) -> int:
    if b <= 0:
        # Each step adds |b| or keeps A, so A never goes below its start.
        return a
    r = a % b
    return min(r, b - r)
