def missing_rolls(rolls: list[int], mean: int, n: int) -> list[int]:
    # The average fixes the total of every roll together, so it fixes what the lost rolls add up to.
    total = mean * (len(rolls) + n)
    known = sum(rolls)
    needed = total - known
    # n dice show at least n (all ones) and at most 6 * n (all sixes).
    if needed < n or needed > 6 * n:
        return []
    result = []
    # Every lost roll gets the same share; the first `extra` of them get one more.
    base, extra = divmod(needed, n)
    for i in range(n):
        result.append(base + 1 if i < extra else base)
    return result
