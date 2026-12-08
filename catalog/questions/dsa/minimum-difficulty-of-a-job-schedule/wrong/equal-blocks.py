def min_difficulty(job_difficulty: list[int], d: int) -> int:
    # Wrong on purpose: cut the jobs into d runs of nearly equal length, ignoring difficulty.
    n = len(job_difficulty)
    if n < d:
        return -1
    base, extra = divmod(n, d)
    total = 0
    start = 0
    for day in range(d):
        size = base + (1 if day < extra else 0)
        total += max(job_difficulty[start:start + size])
        start += size
    return total
