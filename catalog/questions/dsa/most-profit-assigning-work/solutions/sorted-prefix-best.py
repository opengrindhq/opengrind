import bisect


def max_profit_assignment(difficulty: list[int], profit: list[int], worker: list[int]) -> int:
    jobs = sorted(zip(difficulty, profit))
    levels = [d for d, _ in jobs]
    best = []
    top = 0
    for _, p in jobs:
        top = max(top, p)
        best.append(top)
    total = 0
    for ability in worker:
        # Jobs at positions below this index are all doable by this worker.
        i = bisect.bisect_right(levels, ability)
        if i:
            total += best[i - 1]
    return total
