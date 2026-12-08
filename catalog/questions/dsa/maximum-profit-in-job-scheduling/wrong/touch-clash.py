import bisect


def job_scheduling(start_time: list[int], end_time: list[int], profit: list[int]) -> int:
    jobs = sorted(zip(end_time, start_time, profit))
    ends = [end for end, _, _ in jobs]
    best = [0] * (len(jobs) + 1)
    for i, (_, start, gain) in enumerate(jobs, 1):
        k = bisect.bisect_left(ends, start, 0, i - 1)
        best[i] = max(best[i - 1], best[k] + gain)
    return best[-1]
