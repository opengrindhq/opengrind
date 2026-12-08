def missing_rolls(rolls: list[int], mean: int, n: int) -> list[int]:
    needed = mean * (len(rolls) + n) - sum(rolls)
    # Wrong on purpose: only the upper limit is checked, so a total below n is split anyway.
    if needed > 6 * n:
        return []
    base, extra = divmod(needed, n)
    return [base + 1] * extra + [base] * (n - extra)
