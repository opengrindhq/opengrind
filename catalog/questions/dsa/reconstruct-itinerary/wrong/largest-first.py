def find_itinerary(tickets: list[list[str]]) -> list[str]:
    # Wrong on purpose: the stack walk, but it takes the largest destination from each airport first.
    graph = {}
    for src, dst in sorted(tickets):
        graph.setdefault(src, []).append(dst)
    stack = ["JFK"]
    route = []
    while stack:
        top = stack[-1]
        if graph.get(top):
            stack.append(graph[top].pop())
        else:
            route.append(stack.pop())
    return route[::-1]
