def max_vacation_days(flights: list[list[int]], days: list[list[int]]) -> int:
    # Wrong on purpose: forgets that you may stay in the same city, so every week must begin with a flight.
    n, k = len(days), len(days[0])
    unreachable = -1
    total = [unreachable] * n
    total[0] = 0
    for week in range(k):
        now = [unreachable] * n
        for here in range(n):
            if total[here] == unreachable:
                continue
            for there in range(n):
                if flights[here][there] == 1:
                    now[there] = max(now[there], total[here] + days[there][week])
        total = now
    return max(total)
