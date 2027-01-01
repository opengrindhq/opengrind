def min_climb_cost(stairs: int, cost_one: int, cost_two: int, cost_three: int) -> int:
    INF = float("inf")
    short_arrival = [INF] * (stairs + 1)
    long_arrival = [INF] * (stairs + 1)
    short_arrival[0] = 0  # the ground: any jump may start here
    for i in range(1, stairs + 1):
        # A 1-step jump may follow any jump.
        before = min(short_arrival[i - 1], long_arrival[i - 1])
        by_one = before + cost_one
        short_arrival[i] = by_one
        # A long jump may not follow a long jump, so it reads short_arrival only.
        by_two = short_arrival[i - 2] + cost_two if i >= 2 else INF
        by_three = short_arrival[i - 3] + cost_three if i >= 3 else INF
        by_long = min(by_two, by_three)
        long_arrival[i] = by_long
    answer = min(short_arrival[stairs], long_arrival[stairs])
    return answer
