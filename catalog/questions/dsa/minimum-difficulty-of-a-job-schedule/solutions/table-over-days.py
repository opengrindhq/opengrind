from itertools import accumulate


def min_difficulty(job_difficulty: list[int], d: int) -> int:
    n = len(job_difficulty)
    if n < d:
        return -1
    INF = float("inf")
    # best[i]: lowest total for the first i jobs over the days handled so far.
    best = [0] + [INF] * n
    for day in range(1, d + 1):
        fewer, best = best, [INF] * (n + 1)  # fewer: the same totals with one day fewer
        for i in range(1, n + 1):
            # The newest day does jobs p to i - 1. Position p of each list is for one such start.
            # Walk back from job i - 1, keeping the hardest job seen.
            hardest = list(accumulate(reversed(job_difficulty[:i]), max))[::-1]
            total = [before + own for before, own in zip(fewer, hardest)]
            best[i] = min(total)
            start = total.index(best[i])  # the newest day's first job in the cheapest plan
    return best[n]
