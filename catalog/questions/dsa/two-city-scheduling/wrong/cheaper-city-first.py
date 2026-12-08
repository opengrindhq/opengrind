def two_city_sched_cost(costs: list[list[int]]) -> int:
    # Wrong on purpose: each candidate takes their cheaper city while it has room.
    n = len(costs) // 2
    room_a = n
    room_b = n
    total = 0
    for a, b in costs:
        if (a <= b and room_a > 0) or room_b == 0:
            total += a
            room_a -= 1
        else:
            total += b
            room_b -= 1
    return total
