def two_city_sched_cost(costs: list[list[int]]) -> int:
    # Wrong on purpose: the cheapest city A fares go to city A, whatever they cost in city B.
    n = len(costs) // 2
    order = sorted(range(len(costs)), key=lambda i: costs[i][0])
    to_a = set(order[:n])
    return sum(costs[i][0] if i in to_a else costs[i][1] for i in range(len(costs)))
