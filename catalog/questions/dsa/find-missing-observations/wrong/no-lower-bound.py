def missing_rolls(rolls: list[int], mean: int, n: int) -> list[int]:
    total = mean * (len(rolls) + n)
    known = 0
    for roll in rolls:
        known += roll
    needed = total - known
    # Wrong on purpose: only the upper limit is checked, so a needed total below n goes on to be shared out.
    if needed > 6 * n:
        return []
    result = []
    base, extra = divmod(needed, n)
    for i in range(n):
        result.append(base + 1 if i < extra else base)
    return result
