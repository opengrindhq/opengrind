def missing_rolls(rolls: list[int], mean: int, n: int) -> list[int]:
    needed = mean * (len(rolls) + n) - sum(rolls)
    if needed < n or needed > 6 * n:
        return []
    # Wrong on purpose: rounds each lost roll down and drops whatever is left over.
    return [needed // n] * n
