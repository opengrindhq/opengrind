def min_climb_cost(stairs: int, cost_one: int, cost_two: int, cost_three: int) -> int:
    INF = 10 ** 18
    short_arrival = [INF] * (stairs + 1)
    long_arrival = [INF] * (stairs + 1)
    short_arrival[0] = 0
    for i in range(1, stairs + 1):
        short_arrival[i] = min(short_arrival[i - 1], long_arrival[i - 1]) + cost_one
        if i >= 2:
            long_arrival[i] = min(long_arrival[i], short_arrival[i - 2] + cost_two)
        if i >= 3:
            long_arrival[i] = min(long_arrival[i], short_arrival[i - 3] + cost_three)
    return min(short_arrival[stairs], long_arrival[stairs])
