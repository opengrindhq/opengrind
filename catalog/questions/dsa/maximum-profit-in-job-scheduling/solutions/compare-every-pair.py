def job_scheduling(start_time: list[int], end_time: list[int], profit: list[int]) -> int:
    jobs = sorted(zip(end_time, start_time, profit))
    chain = []  # chain[i]: most profit when job i is the last one taken
    for i, (end, start, gain) in enumerate(jobs):
        before = 0  # the best total among the jobs that end by this start
        for j in range(i):
            if jobs[j][0] <= start:
                before = max(before, chain[j])
        chain.append(before + gain)
    return max(chain)
