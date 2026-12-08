def connect_sticks(sticks):
    sticks = list(sticks)
    total = 0
    while len(sticks) > 1:
        sticks.sort()
        joined = sticks[0] + sticks[1]
        total += joined
        sticks = sticks[2:] + [joined]
    return total
