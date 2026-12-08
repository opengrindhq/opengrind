def two_city_sched_cost(costs: list[list[int]]) -> int:
    n = len(costs) // 2
    # Start with everyone in city B, then move the n candidates whose move to city A costs the least extra.
    total = sum(b for _, b in costs)
    extra = sorted(a - b for a, b in costs)
    return total + sum(extra[:n])
