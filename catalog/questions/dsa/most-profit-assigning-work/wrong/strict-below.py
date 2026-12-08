import bisect


def max_profit_assignment(difficulty: list[int], profit: list[int], worker: list[int]) -> int:
    # Wrong on purpose: only jobs strictly easier than the worker's ability count.
    jobs = sorted(zip(difficulty, profit))
    levels = [d for d, _ in jobs]
    best = []
    top = 0
    for _, p in jobs:
        top = max(top, p)
        best.append(top)
    total = 0
    for ability in worker:
        i = bisect.bisect_left(levels, ability)
        if i:
            total += best[i - 1]
    return total
