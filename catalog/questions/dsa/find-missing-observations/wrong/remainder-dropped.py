def missing_rolls(rolls: list[int], mean: int, n: int) -> list[int]:
    total = mean * (len(rolls) + n)
    known = sum(rolls)
    needed = total - known
    if needed < n or needed > 6 * n:
        return []
    result = []
    # Wrong on purpose: every lost roll gets the same share, and the leftover is forgotten.
    base = needed // n
    for i in range(n):
        result.append(base)
    return result
