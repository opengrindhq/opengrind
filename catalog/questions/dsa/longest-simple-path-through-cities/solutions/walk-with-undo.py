def longest_route(cities: int, routes: list[list[int]], start: int, goal: int) -> int:
    graph = [[] for _ in range(cities)]
    for a, b in routes:
        graph[a].append(b)
    best = 0
    on_path = [False] * cities

    def walk(city: int, count: int) -> None:
        nonlocal best
        if city == goal:
            best = max(best, count)
            return
        on_path[city] = True
        for next_city in graph[city]:
            if not on_path[next_city]:
                walk(next_city, count + 1)
        on_path[city] = False

    walk(start, 1)
    return best
