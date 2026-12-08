def job_scheduling(start_time: list[int], end_time: list[int], profit: list[int]) -> int:
    order = sorted(range(len(profit)), key=lambda i: -profit[i])
    taken = []
    total = 0
    for i in order:
        if all(end_time[i] <= start_time[j] or end_time[j] <= start_time[i] for j in taken):
            taken.append(i)
            total += profit[i]
    return total
