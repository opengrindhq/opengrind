def longest_route(cities: int, routes: list[list[int]], start: int, goal: int) -> int:
    # Wrong on purpose: a city stays marked after the search leaves it, so later branches can't use it.
    graph = [[] for _ in range(cities)]
    for a, b in routes:
        graph[a].append(b)
    best = 0
    visited = set()

    def walk(city: int, count: int) -> None:
        nonlocal best
        if city == goal:
            best = max(best, count)
            return
        visited.add(city)
        for nxt in graph[city]:
            if nxt not in visited:
                walk(nxt, count + 1)

    walk(start, 1)
    return best
