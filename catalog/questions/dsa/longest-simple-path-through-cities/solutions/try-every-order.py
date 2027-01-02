def longest_route(cities: int, routes: list[list[int]], start: int, goal: int) -> int:
    has_route = [[False] * cities for _ in range(cities)]
    for a, b in routes:
        has_route[a][b] = True
    best = 0
    orders = [[start]]  # every order of cities to put before the goal; the list grows as we read it
    for order in orders:
        plan = order + [goal]
        last = len(plan) - 1
        reached = 0  # the position in the plan that its routes get us to
        while reached < last and has_route[plan[reached]][plan[reached + 1]]:
            reached += 1
        count = len(plan) if reached == last else 0
        best = max(best, count)
        for city in range(cities):
            if city != goal and city not in order:
                orders.append(order + [city])
    return best
