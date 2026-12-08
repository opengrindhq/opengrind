def travel_cost(r1: int, r2: int, n: int, x: int) -> int:
    # Wrong on purpose: drops the leftover minutes instead of charging them as an hour.
    hours = x // 60
    if hours <= n:
        return hours * r1
    return n * r1 + (hours - n) * r2
