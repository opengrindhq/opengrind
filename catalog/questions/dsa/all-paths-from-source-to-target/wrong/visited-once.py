def all_paths_source_target(graph):
    target = len(graph) - 1
    route = [0]
    routes = []
    seen = set()

    def walk(node):
        if node == target:
            routes.append(list(route))
            return
        for nxt in graph[node]:
            if nxt in seen:
                continue
            seen.add(nxt)
            route.append(nxt)
            walk(nxt)
            route.pop()

    walk(0)
    return routes
