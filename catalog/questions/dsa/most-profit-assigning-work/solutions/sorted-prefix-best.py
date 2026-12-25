def max_profit_assignment(difficulty: list[int], profit: list[int], worker: list[int]) -> int:
    n = len(difficulty)
    jobs = sorted(zip(difficulty, profit))
    # best[i] is the highest profit among the jobs at positions 0 through i.
    best = []
    top = 0
    for level, pay in jobs:
        top = max(top, pay)
        best.append(top)
    total = 0
    for ability in worker:
        # Find the first position whose difficulty is above the ability.
        lo, hi = 0, n
        while lo < hi:
            mid = (lo + hi) // 2
            level = jobs[mid][0]
            if level <= ability:
                lo = mid + 1
            else:
                hi = mid
        # The hardest job this worker can do, or -1 when even the easiest is too hard.
        last = lo - 1
        earned = best[last] if last >= 0 else 0
        total += earned
    return total
