def max_vacation_days(flights: list[list[int]], days: list[list[int]]) -> int:
    n, k = len(days), len(days[0])
    unreachable = -1
    total = [unreachable] * n  # best vacation days so far, ending the current week in each city
    total[0] = 0
    for week in range(k):
        now = [unreachable] * n
        for here in range(n):
            if total[here] == unreachable:
                continue
            for there in range(n):
                if there == here or flights[here][there] == 1:
                    now[there] = max(now[there], total[here] + days[there][week])
        total = now
    return max(total)
