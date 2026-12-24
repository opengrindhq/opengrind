import bisect


def job_scheduling(start_time: list[int], end_time: list[int], profit: list[int]) -> int:
    jobs = sorted(zip(end_time, start_time, profit))
    ends = [end for end, _, _ in jobs]
    best = [0] * (len(jobs) + 1)  # best[i]: most profit from the first i jobs in end order
    for i, (end, start, gain) in enumerate(jobs, 1):
        # The jobs that end by this job's start are a prefix of the end order, all before this job.
        k = bisect.bisect_right(ends, start, 0, i - 1)
        take = best[k] + gain
        skip = best[i - 1]
        best[i] = max(take, skip)
    return best[-1]
