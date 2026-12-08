def find_itinerary(tickets: list[list[str]]) -> list[str]:
    # Wrong on purpose: takes the smallest onward ticket and stops at the first dead end.
    graph = {}
    for src, dst in sorted(tickets):
        graph.setdefault(src, []).append(dst)
    path = ["JFK"]
    current = "JFK"
    while graph.get(current):
        current = graph[current].pop(0)
        path.append(current)
    return path
