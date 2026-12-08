def missing_rolls(rolls: list[int], mean: int, n: int) -> list[int]:
    # The lost rolls must total this much for every roll together to average to mean.
    needed = mean * (len(rolls) + n) - sum(rolls)
    if needed < n or needed > 6 * n:
        return []
    base, extra = divmod(needed, n)
    return [base + 1] * extra + [base] * (n - extra)
