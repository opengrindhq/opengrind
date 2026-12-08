def job_scheduling(start_time: list[int], end_time: list[int], profit: list[int]) -> int:
    order = sorted(range(len(profit)), key=lambda i: end_time[i])
    last_end = 0
    total = 0
    for i in order:
        if start_time[i] >= last_end:
            last_end = end_time[i]
            total += profit[i]
    return total
