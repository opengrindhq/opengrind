def find_itinerary(tickets: list[list[str]]) -> list[str]:
    graph = {}
    for src, dst in sorted(tickets, reverse=True):
        graph.setdefault(src, []).append(dst)
    stack = ["JFK"]
    route = []
    while stack:
        top = stack[-1]
        if graph.get(top):
            stack.append(graph[top].pop())
        else:
            # No ticket left: everything after this stop is already recorded.
            route.append(stack.pop())
    return route[::-1]
