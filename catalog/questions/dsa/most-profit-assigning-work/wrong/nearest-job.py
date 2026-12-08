import bisect


def max_profit_assignment(difficulty: list[int], profit: list[int], worker: list[int]) -> int:
    # Wrong on purpose: each worker takes the job nearest below their ability, not the best one.
    jobs = sorted(zip(difficulty, profit))
    levels = [d for d, _ in jobs]
    total = 0
    for ability in worker:
        i = bisect.bisect_right(levels, ability)
        if i:
            total += jobs[i - 1][1]
    return total
